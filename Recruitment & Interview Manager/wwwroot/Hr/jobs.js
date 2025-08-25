document.addEventListener("DOMContentLoaded", () => {
    // ✅ Display username in header
    const username = localStorage.getItem("userName") || "HR User";
    document.getElementById("userNameSpan").textContent = username;

    // ✅ Logout functionality
    const logoutBtn = document.getElementById("logoutBtn");
    if (logoutBtn) {
        logoutBtn.addEventListener("click", () => {
            localStorage.clear();
            window.location.href = "/login/login.html";
        });
    }

    loadJobs();
});

async function loadJobs() {
    const hrId = localStorage.getItem("id");
    const token = localStorage.getItem("token");

    try {
        const response = await fetch(`http://localhost:5256/api/Job/GetByHrId/${hrId}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${token}`
            }
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const result = await response.json();
        const jobs = result.data;  // ✅ Expected jobs array
        const jobsTableBody = document.querySelector("#jobsTable tbody");
        jobsTableBody.innerHTML = "";

        if (!Array.isArray(jobs) || jobs.length === 0) {
            jobsTableBody.innerHTML = `
                <tr>
                    <td colspan="5">No jobs found.</td>
                </tr>`;
            return;
        }

        jobs.forEach(job => {
            const row = document.createElement("tr");
            console.log(job.jobId);
            row.innerHTML = `
                <td>${job.title}</td>
                <td>${job.description}</td>
                <td>${job.location}</td>
                 <td>${job.companyName}</td>
                <td>${new Date(job.deadline).toLocaleDateString()}</td>
                <td>
                    <button class="update-btn" onclick="editJob(${job.jobId})">Update</button>
                    <button class="delete-btn" onclick="deleteJob(${job.jobId}, this)">Delete</button>
                </td>
            `;
            jobsTableBody.appendChild(row);
        });

    } catch (error) {
        console.error("Error loading jobs:", error);
        document.querySelector("#jobsTable tbody").innerHTML = `
            <tr>
                <td colspan="5">Failed to load jobs.</td>
            </tr>`;
    }
}

async function deleteJob(jobId, btn) {
    const token = localStorage.getItem("token");

    if (!confirm("Are you sure you want to delete this job?")) return;

    try {
        const response = await fetch(`http://localhost:5256/api/Job/Delete/?id=${jobId}`, {
            method: "DELETE",
            headers: {
                "Authorization": `Bearer ${token}`
            }
        });

        if (response.ok) {
            alert("Job deleted successfully ✅");
            const row = btn.closest("tr");
            if (row) row.remove();

            const jobsTableBody = document.querySelector("#jobsTable tbody");
            if (jobsTableBody.children.length === 0) {
                jobsTableBody.innerHTML = `
                    <tr>
                        <td colspan="5">No jobs found.</td>
                    </tr>`;
            }
        } else {
            const result = await response.json();
            alert(result.message || "Failed to delete job ❌");
        }
    } catch (error) {
        console.error("Error deleting job:", error);
        alert("Something went wrong!");
    }
}

function editJob(jobId) {
    localStorage.setItem("editJobId", jobId);
    window.location.href = "Update.html";
}
