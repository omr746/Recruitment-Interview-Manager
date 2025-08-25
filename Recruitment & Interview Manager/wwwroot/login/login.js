document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("loginForm");
    const messageEl = document.getElementById("message");

    form.addEventListener("submit", async (e) => {
        e.preventDefault();

        const userName = document.getElementById("userName").value.trim();
        const password = document.getElementById("password").value;

        const payload = { userName, password };

        try {
            const response = await fetch("http://localhost:5256/api/Auth/Login", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(payload),
            });

            let result = {};
            try {
                result = await response.json();
            } catch {
                console.warn("Non-JSON response");
            }
            console.log("Login API result:", result);

            if (response.ok) {
                messageEl.textContent = "✅ Login successful! Redirecting...";
                messageEl.style.color = "green";
                const token = result?.data?.token ?? result?.token;
                const name = result?.data?.UserName ?? userName;  // ✅ fallback to input
                const id = result?.data?.userId;
                console.log(id);
                console.log(result.data.role);
                // Save to localStorage
                if (token) localStorage.setItem("token", token);
                localStorage.setItem("userName", name);
                localStorage.setItem("id", id);
                // Redirect
                if (result.data.role == 'User') {
                    setTimeout(() => {
                        window.location.href = "/User/Home.html";
                    }, 1000);
                }
                else {
                    setTimeout(() => {
                        window.location.href = "/Hr/jobs.html";
                    }, 1000);
                }
            } else {
                const msg = result?.message ||
                    (response.status === 401 ? "Invalid username or password" : "Login failed!");
                messageEl.textContent = "❌ " + msg;
                messageEl.style.color = "red";
            }
        } catch (err) {
            messageEl.textContent = "⚠️ Network/Server error!";
            messageEl.style.color = "red";
            console.error("Fetch error:", err);
        }
    });
});
