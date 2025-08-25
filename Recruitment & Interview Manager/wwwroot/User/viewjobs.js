document.addEventListener("DOMContentLoaded", async () => {
    const jobList = document.getElementById("jobList");
    const modal = document.getElementById("applyModal");
    const closeModal = document.getElementById("closeModal");
    const applyForm = document.getElementById("applyForm");

    const applicantId = localStorage.getItem("id"); // user id from login
    const token = localStorage.getItem("token");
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

    // ✅ Fetch active jobs
    try {
        const response = await fetch("http://localhost:5256/api/Job/GetActiveJobs", {
            headers: { "Authorization": `Bearer ${token}` }
        });

        const result = await response.json();

        if (!response.ok) {
            jobList.innerHTML = `<p style="color:red;">${result.message || "Failed to load jobs"}</p>`;
            return;
        }

        jobList.innerHTML = "";
        result.data.forEach(job => {
            const div = document.createElement("div");
            div.className = "job-card";
            div.innerHTML = `
                <h3>${job.title}</h3>
                <p><b>Company:</b> ${job.companyName}</p>
                <p><b>Location:</b> ${job.location}</p>
                <p><b>Description:</b> ${job.description}</p>
                <p><b>Deadline:</b> ${new Date(job.deadline).toLocaleDateString()}</p>
                
                <button onclick="openApplyModal(${job.jobId})">Apply</button>
            `;
            jobList.appendChild(div);
        });

    } catch (err) {
        jobList.innerHTML = `<p style="color:red;">Error: ${err.message}</p>`;
    }

    // ✅ Open modal
    window.openApplyModal = function (jobId) {
        document.getElementById("JobId").value = jobId;
        document.getElementById("ApplicantId").value = applicantId;
        modal.style.display = "block";
    };

    // ✅ Close modal
    closeModal.onclick = () => { modal.style.display = "none"; };
    window.onclick = (event) => { if (event.target == modal) modal.style.display = "none"; };

    // ✅ Submit application
    applyForm.addEventListener("submit", async (e) => {
        e.preventDefault();

        const fileInput = document.getElementById("ResumeFile");
        if (!fileInput.files[0]) {
            alert("Please select a resume file.");
            return;
        }

        const formData = new FormData();
        formData.append("ApplicantId", applicantId);
        formData.append("JobId", Number(document.getElementById("JobId").value));
        formData.append("ResumeFile", fileInput.files[0]);
        for (let pair of formData.entries()) {
            console.log(pair[0], pair[1]);
        }
        try {
            const response = await fetch("http://localhost:5256/api/Application/Add", {
                method: "POST",
                headers: { "Authorization": `Bearer ${token}` },
                body: formData
            });

            const result = await response.json();

            if (response.ok) {
                alert("✅ Application submitted successfully!");
                modal.style.display = "none";
                applyForm.reset();
            } else {
                alert("❌ " + (result.message || "Failed to apply"));
            }

        } catch (err) {
            alert("❌ Error: " + err.message);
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