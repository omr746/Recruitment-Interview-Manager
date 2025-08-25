document.addEventListener("DOMContentLoaded", async () => {
    // ✅ Show username in header
    const username = localStorage.getItem("userName") || "HR User";
    document.getElementById("userNameSpan").textContent = username;

    // ✅ Logout
    document.getElementById("logoutBtn").addEventListener("click", () => {
        localStorage.clear();
        window.location.href = "/login/login.html";
    });

    const jobId = localStorage.getItem("editJobId");
    const token = localStorage.getItem("token");
   

    if (!jobId) {
        alert("No job selected for update!");
        window.location.href = "Jobs.html";
        return;
    }

    // ✅ Fetch job details
    try {
        const response = await fetch(`http://localhost:5256/api/Job/GetById/${jobId}`, {
            method: "GET",
            headers: {
                "Authorization": `Bearer ${token}`
            }
        });

        if (response.ok) {
            const result = await response.json();
            const job = result.data;
            hrid=job.hRId
            document.getElementById("title").value = job.title;
            document.getElementById("company").value = job.companyName;
            document.getElementById("description").value = job.description;
            document.getElementById("location").value = job.location;
            document.getElementById("deadline").value = job.deadline.split("T")[0];

            

        } else {
            alert("Failed to load job details!");
        }
    } catch (error) {
        console.error("Error loading job:", error);
    }

    // ✅ Handle form submit
    document.getElementById("updateJobForm").addEventListener("submit", async (e) => {
        e.preventDefault();

        const jobData = {
            title: document.getElementById("title").value,
            description: document.getElementById("description").value,
            location: document.getElementById("location").value,
            deadline: document.getElementById("deadline").value,
            createdAt: new Date().toISOString(),
            company: document.getElementById("company").value,
            hrid: localStorage.getItem("id")

        };

        try {
            const response = await fetch(`http://localhost:5256/api/Job/Update/?id=${jobId}`, {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json",
                    "Authorization": `Bearer ${token}`
                },
                body: JSON.stringify(jobData)
            });

            const result = await response.json();

            if (response.ok) {
                document.getElementById("responseMessage").innerText = result.alert || "Job updated successfully ✅";
                setTimeout(() => {
                    window.location.href = "Jobs.html";
                }, 1500);
            } else {
                document.getElementById("responseMessage").innerText = result.message || "Failed to update job ❌";
            }
        } catch (error) {
            console.error("Error updating job:", error);
            document.getElementById("responseMessage").innerText = "Something went wrong!";
        }
    });
});
