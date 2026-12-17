// Contact form submission
async function sendForm(event) {
    event.preventDefault();

    const form = event.currentTarget;
    const submitButton = form.querySelector('button[type="submit"]');

    const data = {
        name: document.getElementById("name").value.trim(),
        email: document.getElementById("email").value.trim(),
        message: document.getElementById("message").value.trim(),
        phoneNumber: Number(document.getElementById("phone").value)
    };

    submitButton.disabled = true;
    submitButton.textContent = "Sender...";

    try {
        const response = await fetch("/api/contact", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (response.ok) {
            alert("Takk! Din forespørsel er sendt.");
            form.reset();
        } else if (response.status === 400) {
            alert("Vennligst kontroller at alle feltene er fylt ut riktig.");
        } else if (response.status === 429) {
            alert("Du har sendt for mange forespørsler. Vennligst prøv igjen senere.");
        } else {
            alert("Noe gikk galt. Vennligst prøv igjen senere.");
        }

    } catch (error) {
        alert("Kunne ikke koble til serveren. Kontroller internettforbindelsen din.");
    } finally {
        submitButton.disabled = false;
        submitButton.textContent = "Send";
    }
}

document.getElementById("contactForm")
    ?.addEventListener("submit", sendForm);