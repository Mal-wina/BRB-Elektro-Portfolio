const params = new URLSearchParams(window.location.search);

if (params.get("error") === "unauthorized") {
    document.getElementById("error-msg").hidden = false;
}