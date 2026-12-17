document.addEventListener("DOMContentLoaded", loadInquiries);

async function getCsrfToken() {
    const response = await fetch("/api/auth/csrf", {
        credentials: "same-origin",
        cache: "no-store"
    });

    if (!response.ok) {
        if (response.status === 401) {
            window.location.href = "/login.html";
        }

        if (response.status === 403) {
            window.location.href =
                "/login.html?error=unauthorized";
        }

        throw new Error("Failed to retrieve CSRF token");
    }

    const data = await response.json();
    return data.token;
}

async function callApi(url, options = {}) {
    const method = (options.method || "GET").toUpperCase();

    const headers = new Headers(options.headers || {});
    headers.set("Content-Type", "application/json");

    if (["POST", "PUT", "PATCH", "DELETE"].includes(method)) {
        headers.set("X-CSRF-TOKEN", await getCsrfToken());
    }

    const response = await fetch(url, {
        ...options,
        credentials: "same-origin",
        headers: headers
    });

    if (response.status === 401) {
        window.location.href = "/login.html";
        throw new Error("Authentication required");
    }

    if (response.status === 403) {
        window.location.href = "/login.html?error=unauthorized";
        throw new Error("Access denied");
    }

    return response;
}

async function loadInquiries() {
    const response = await callApi("/api/inquiry");

    if (!response.ok) {
        console.error("Failed to load inquiries");
        return;
    }

    const data = await response.json();

    const table = document.getElementById("InquiryTable");
    table.replaceChildren();

    data.forEach(i => {
        const row = document.createElement("tr");

        const values = [
            i.id,
            i.name,
            i.epost,
            i.telefon,
            i.beskrivelse,
            i.dato,
            i.status,
            i.betaling ? "Yes" : "No"
        ];

        values.forEach(value => {
            const cell = document.createElement("td");
            cell.textContent = value ?? "";
            row.appendChild(cell);
        });

        const actions = document.createElement("td");

        const editButton = document.createElement("button");
        editButton.className = "btn-edit";
        editButton.textContent = "Edit";

        editButton.addEventListener("click", () => {
            editInquiry(i.id);
        });

        const deleteButton = document.createElement("button");
        deleteButton.className = "btn-delete";
        deleteButton.textContent = "Delete";

        deleteButton.addEventListener("click", () => {
            deleteInquiry(i.id);
        });

        actions.appendChild(editButton);
        actions.appendChild(deleteButton);

        row.appendChild(actions);
        table.appendChild(row);
    });
}


async function deleteInquiry(id) {
    if (!confirm("Are you sure you want to delete inquiry?")) {
        return;
    }

    try {
        // const token = sessionStorage.getItem('google_token');
        // const response = await fetch(`/api/inquiry/${id}`, {
        //     method: "DELETE",
        //     headers: {
        //         'Authorization': `Bearer ${token}`
        //     }
        // });
        const response = await callApi(`/api/inquiry/${id}`, {
            method: "DELETE"
        })

        if (response.ok) {
            alert("Inquiry deleted");
            loadInquiries();
        } else {
            alert("Failed to delete inquiry.");
        }

    } catch (error) {
        console.error(error);
        alert("Something went wrong.");
    }

}

//adding inquiry through form

async function sendInquiry(event) {
    event.preventDefault();
    const betaling = document.getElementById("payment").value == "true" ?
        true : false;

    const inquiry = {
        name: document.getElementById("name").value,
        epost: document.getElementById("email").value,
        telefon: document.getElementById("phone").value,
        beskrivelse: document.getElementById("description").value,
        dato: document.getElementById("date").value,
        status: document.getElementById("status").value,
        betaling
    };

    try {
    /*    const token = sessionStorage.getItem('google_token');
        const response = await fetch("/api/inquiry", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(inquiry)
        }); */
        const response = await callApi("/api/inquiry", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(inquiry)
        })

        if (response.ok) {
            alert("Inquiry saved to database!");
            document.querySelector("form").reset();
            loadInquiries();
        } else {
            alert("Failed to save inquiry.");
        }

    } catch (error) {
        console.error(error);
        alert("Something went wrong.");
    }


}

//editing inquiry//




async function fetchInquiry(id){
 /*   const token = sessionStorage.getItem('google_token');
    console.log("Loading inquiry with id");
    const response = await fetch(`/api/inquiry/${id}`, {
        headers: { 
            'Authorization': `Bearer ${token}`
        }
    }); */

    const response = await callApi(`/api/inquiry/${id}`)
    const data = await response.json();
    return data; 
}

async function editInquiry(id) {
    
    const inquiry = await fetchInquiry(id);
    document.getElementById("modalOverlay").style.display = "flex";

    document.getElementById("editId").value = inquiry.id;
    document.getElementById("editName").value = inquiry.name;
    document.getElementById("editEpost").value = inquiry.epost;
    document.getElementById("editTelefon").value = inquiry.telefon;
    document.getElementById("editBeskrivelse").value = inquiry.beskrivelse;
    document.getElementById("editDato").value = inquiry.dato;
    document.getElementById("editStatus").value = inquiry.status;
    document.getElementById("editBetaling").value = inquiry.betaling;
}

//saving edit into database//

async function saveEditForm(event) {
    event.preventDefault();
    const betaling = document.getElementById("editBetaling").value == "true" ?
        true : false;

    const id = document.getElementById("editId").value;

    const inquiry = {
        name: document.getElementById("editName").value,
        epost: document.getElementById("editEpost").value,
        telefon: document.getElementById("editTelefon").value,
        beskrivelse: document.getElementById("editBeskrivelse").value,
        dato: document.getElementById("editDato").value,
        status: document.getElementById("editStatus").value,
        betaling
    };

    try {
    /*    const token = sessionStorage.getItem('google_token');
        const response = await fetch(`/api/inquiry/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify(inquiry) */
        const response = await callApi(`/api/inquiry/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(inquiry)
        });

        if (response.ok) {
            alert("Inquiry saved to database!");
            document.querySelector("form").reset();
            loadInquiries();
            closeEditForm();
        } else {
            alert("Failed to save inquiry.");
        }

    } catch (error) {
        console.error(error);
        alert("Something went wrong.");
    }
}

//closing the form //
function closeEditForm(e) {
    if (e) e.preventDefault();
    document.getElementById("modalOverlay").style.display = "none";
}

//close edit inquiry modal//

document.getElementById("modalOverlay").addEventListener("click", function(e) {
    if (e.target === this) {
        this.style.display = "none";
    }
});

async function logout() {
    try {
        const response = await callApi("/api/auth/logout", {
            method: "POST"
        });

        if (response.ok) {
            window.location.replace("/login.html");
        } else {
            console.error("Logout status:", response.status);
            console.error("Logout response:", await response.text());

            alert("Failed to log out.");
        }
    } catch (error) {
        console.error("Logout failed:", error);
    }
}

document.getElementById("logout-btn")
    ?.addEventListener("click", logout);

document.getElementById("addForm")
    ?.addEventListener("submit", sendInquiry);

document.getElementById("editForm")
    ?.addEventListener("submit", saveEditForm);

document.getElementById("cancelEditBtn")
    ?.addEventListener("click", closeEditForm);

