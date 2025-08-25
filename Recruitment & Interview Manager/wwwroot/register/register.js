document.getElementById("registerForm").addEventListener("submit", async function (e) {
    e.preventDefault();

    const userName = document.getElementById("userName").value;
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const confirmPassword = document.getElementById("confirmPassword").value;
    const role = document.getElementById("role").value;

    const messageEl = document.getElementById("message");

    if (password !== confirmPassword) {
        messageEl.textContent = "❌ Passwords do not match!";
        messageEl.style.color = "red";
        return;
    }

    const payload = {
        userName,
        email,
        password,
        confirmPassword,
        role
    };

    try {
        const response = await fetch("http://localhost:5256/api/Auth/Register", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            messageEl.textContent = "✅ Registration successful! Redirecting to login...";
            messageEl.style.color = "green";

            // wait 2 seconds then redirect to login page
            setTimeout(() => {
                window.location.href = "../login/login.html";  // 👈 adjust path if needed
            }, 2000);

        } else {
            const error = await response.json();
            messageEl.textContent = "❌ " + (error.message || "Registration failed!");
            messageEl.style.color = "red";
        }
    } catch (err) {
        messageEl.textContent = "⚠️ Server error!";
        messageEl.style.color = "red";
    }
});
