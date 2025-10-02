console.log("JavaScript loaded")

const rememberForm = document.querySelector("#create-new-memory")
const memoryDisplay = document.querySelector("#memories")

rememberForm.addEventListener("submit", (event) => {
  event.preventDefault();

  const description = rememberForm.querySelector("input").value

  fetch("http://localhost:5038/memorize", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      Description: description
    })
  })

  rememberForm.reset();
})
