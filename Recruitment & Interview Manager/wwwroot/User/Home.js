document.addEventListener("DOMContentLoaded", async () => {
    // ✅ Display username in header
    const username = localStorage.getItem("userName") || "Applicant";
    document.getElementById("userNameSpan").textContent = username;

    // ✅ Logout functionality
    const logoutBtn = document.getElementById("logoutBtn");
    if (logoutBtn) {
        logoutBtn.addEventListener("click", () => {
            localStorage.clear();
            window.location.href = "/login/login.html";
        });
    }

    // ✅ Load notifications (badge only at start)
    await loadNotifications();

    // ✅ Load applied jobs
    await loadApplications();

    // ✅ Toggle dropdown on bell click
    const btn = document.getElementById("notificationBtn");
    const dropdown = document.getElementById("notificationDropdown");
    btn.addEventListener("click", () => {
        dropdown.classList.toggle("show");  // toggle visibility
    });

    // ✅ Close dropdown if click outside
    document.addEventListener("click", (event) => {
        if (!btn.contains(event.target) && !dropdown.contains(event.target)) {
            dropdown.classList.remove("show");
        }
    });
});

// ==================== 🔔 NOTIFICATIONS ====================
async function loadNotifications() {
    const userId = localStorage.getItem("id");
    const token = localStorage.getItem("token");
    const dropdown = document.getElementById("notificationDropdown");
    const btn = document.getElementById("notificationBtn");

    try {
        const response = await fetch(`http://localhost:5256/api/Notification/GetByuserId/${userId}`, {
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (!response.ok) throw new Error("Failed to fetch notifications");

        const result = await response.json();
        const notifications = result.data;
        dropdown.innerHTML = "";

        if (!Array.isArray(notifications) || notifications.length === 0) {
            dropdown.innerHTML = "<p>No notifications</p>";
            btn.setAttribute("data-count", "0");
            return;
        }

        // Sort DESC (latest first)
        notifications.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));

        // show count badge
        btn.setAttribute("data-count", notifications.length);

        // build dropdown items
        notifications.forEach(n => {
            const item = document.createElement("p");
            const date = new Date(n.createdAt).toLocaleDateString();
            item.textContent = `${n.message} (${date})`;
            dropdown.appendChild(item);
        });

    } catch (err) {
        console.error("Error loading notifications:", err);
        dropdown.innerHTML = "<p style='color:red;'>Error loading notifications</p>";
    }
}

// ==================== 📌 APPLIED JOBS ====================
async function loadApplications() {
    const userId = localStorage.getItem("id"); // applicant id
    const token = localStorage.getItem("token");
    const tableBody = document.querySelector("#applicationsTable tbody");

    try {
        const response = await fetch(`http://localhost:5256/api/Application/GetJobByUserId/${userId}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${token}`
            }
        });

        if (!response.ok) throw new Error(`HTTP error! status: ${response.status}`);

        const result = await response.json();
        const applications = result.data?.value || result; // handle both wrapper & raw
        console.log(applications);
        tableBody.innerHTML = "";

        if (!Array.isArray(applications) || applications.length === 0) {
            tableBody.innerHTML = `<tr><td colspan="6">No applications found.</td></tr>`;
            return;
        }

        applications.forEach(app => {
            const row = document.createElement("tr");
            row.innerHTML = `
                <td>${app.jobTitle}</td>
                <td>${app.companyName}</td>
                <td>${app.location}</td>
                <td>${new Date(app.appliedAt).toLocaleDateString()}</td>
                <td><a href="${app.resumeUrl}" target="_blank">View Resume</a></td>
                <td>${app.status}</td>
            `;
            tableBody.appendChild(row);
        });

    } catch (err) {
        console.error("Error loading applications:", err);
        tableBody.innerHTML = `<tr><td colspan="6" style="color:red;">Failed to load applications</td></tr>`;
    }
}
