document.addEventListener("DOMContentLoaded", () => {
    // ✅ Show username in header
    const username = localStorage.getItem("userName") || "HR User";
    document.getElementById("userNameSpan").textContent = username;

    // ✅ Logout
    const logoutBtn = document.getElementById("logoutBtn");
    if (logoutBtn) {
        logoutBtn.addEventListener("click", () => {
            localStorage.clear();
            window.location.href = "/login/login.html";
        });
    }
});

document.addEventListener("DOMContentLoaded", async () => {
    const applicationsList = document.getElementById("applicationsList");
    const modal = document.getElementById("interviewModal");
    const closeModal = document.getElementById("closeInterviewModal");
    const interviewForm = document.getElementById("interviewForm");

    const token = localStorage.getItem("token");
    const hrId = localStorage.getItem("id"); // ✅ HR ID

    // ✅ Fetch applications
    try {
        const response = await fetch(`http://localhost:5256/api/Application/GetApplicationsForHr/${hrId}`, {
            headers: { "Authorization": `Bearer ${token}` }
        });

        let result = {};
        try {
            result = await response.json();
        } catch {
            result = {};
        }

        if (!response.ok) {
            applicationsList.innerHTML = `<p style="color:red;">${result.message || "Failed to load applications"}</p>`;
            return;
        }

        applicationsList.innerHTML = "";
        const applications = result.data?.value || result.data || result || [];

        if (!Array.isArray(applications) || applications.length === 0) {
            applicationsList.innerHTML = `<p>No applications found for your posted jobs.</p>`;
            return;
        }

        applications.forEach(app => {
            const div = document.createElement("div");
            div.className = "application-card";
            div.id = `application-${app.applicationId}`;
            div.innerHTML = `
    <div class="application-info">
        <p><b>Job:</b> ${app.jobTitle}</p>
        <p><b>Applicant:</b> ${app.applicantName} (${app.applicantEmail})</p>
        <p><b>Status:</b> ${app.status}</p>
        <p><b>Applied At:</b> ${new Date(app.appliedAt).toLocaleDateString()}</p>
        <p><b>Resume:</b> <a href="${app.resumeUrl}" target="_blank">View Resume</a></p>
    </div>
    <div class="card-actions">
        <button class="interview-btn" onclick="openInterviewModal(${app.applicationId})">Schedule Interview</button>
        <button class="reject-btn" onclick="rejectApplication(${app.applicationId})">Reject</button>
    </div>
`;

            applicationsList.appendChild(div);
        });

    } catch (err) {
        applicationsList.innerHTML = `<p style="color:red;">Error: ${err.message}</p>`;
    }

    // ✅ Open modal
    window.openInterviewModal = function (applicationId) {
        document.getElementById("ApplicationId").value = applicationId;
        modal.style.display = "block";
    };

    // ✅ Close modal
    closeModal.addEventListener("click", () => { modal.style.display = "none"; });
    window.addEventListener("click", (event) => {
        if (event.target === modal) modal.style.display = "none";
    });

    // ✅ Schedule Interview
    interviewForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const formData = {
            applicationId: Number(document.getElementById("ApplicationId").value),
            scheduledAt: document.getElementById("ScheduledAt").value,
            location: document.getElementById("Location").value,
            notes: document.getElementById("Notes").value
        };

        try {
            const response = await fetch("http://localhost:5256/api/Interview/Add", {
                method: "POST",
                headers: {
                    "Authorization": `Bearer ${token}`,
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(formData)
            });

            let result = {};
            try { result = await response.json(); } catch { result = {}; }

            if (response.ok) {
                alert("✅ Interview scheduled successfully!");
                modal.style.display = "none";
                interviewForm.reset();
            } else {
                alert("❌ " + (result.message || "Failed to schedule"));
            }

        } catch (err) {
            alert("❌ Error: " + err.message);
        }
    });

    // ✅ Reject Application
    window.rejectApplication = async function (applicationId) {
        if (!confirm("Are you sure you want to reject this application?")) return;

        try {

            const response = await fetch(`http://localhost:5256/api/Notification/Reject?appid=${applicationId}`, {
                method: "PUT",
                headers: { "Authorization": `Bearer ${token}` }
            });

            let result = {};
            try { result = await response.json(); } catch { result = {}; }

            if (response.ok) {
                alert("❌ Application rejected!");
                const card = document.getElementById(`application-${applicationId}`);
                if (card) card.remove(); // ✅ remove from DOM instead of reload
            } else {
                alert("❌ " + (result.message || "Failed to reject application"));
            }
        } catch (err) {
            alert("❌ Error: " + err.message);
        }
    };
});
