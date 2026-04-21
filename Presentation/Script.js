async function fetchData(url) {
  try {
    const response = await fetch(url);
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    const data = await response.json();
    return data;
  } catch (error) {
    console.error("Error fetching data:", error);
    throw error;
  }
}

// Function to make a POST request
async function postData(url, data) {
  try {
    const response = await fetch(url, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    const responseData = await response.json();
    return responseData;
  } catch (error) {
    console.error("Error posting data:", error);
    throw error;
  }
}

// Function to make a PUT request
async function updateData(url, data) {
  try {
    const response = await fetch(url, {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(data),
    });
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    const responseData = await response.json();
    return responseData;
  } catch (error) {
    console.error("Error updating data:", error);
    throw error;
  }
}

// Function to make a DELETE request
async function deleteData(url) {
  try {
    const response = await fetch(url, {
      method: "DELETE",
    });
    if (!response.ok) {
      throw new Error(`HTTP error! status: ${response.status}`);
    }
    return true;
  } catch (error) {
    console.error("Error deleting data:", error);
    throw error;
  }
}

// Function to render JSON data into an HTML table
function renderTable(data, containerId) {
  // Get the container element
  const container = document.getElementById(containerId);
  if (!container) {
    console.error(`Container with ID ${containerId} not found`);
    return;
  }

  // Create table element
  const table = document.createElement("table");
  table.className = "data-table";
  table.style.borderCollapse = "collapse";
  table.style.width = "100%";
  table.style.marginTop = "20px";

  // Create table header
  const thead = document.createElement("thead");
  const headerRow = document.createElement("tr");

  // Get headers from the first object's keys
  if (data.length > 0) {
    const headers = Object.keys(data[0]);
    headers.forEach((header) => {
      const th = document.createElement("th");
      th.textContent = header.charAt(0).toUpperCase() + header.slice(1);
      th.style.padding = "10px";
      th.style.border = "1px solid #ddd";
      th.style.backgroundColor = "#f2f2f2";
      headerRow.appendChild(th);
    });
  }
  thead.appendChild(headerRow);
  table.appendChild(thead);

  // Create table body
  const tbody = document.createElement("tbody");
  data.forEach((item) => {
    const row = document.createElement("tr");
    Object.values(item).forEach((value) => {
      const td = document.createElement("td");
      td.textContent = value;
      td.style.padding = "10px";
      td.style.border = "1px solid #ddd";
      row.appendChild(td);
    });
    tbody.appendChild(row);
  });
  table.appendChild(tbody);

  // Clear container and append table
  container.innerHTML = "";
  container.appendChild(table);
}

// Modified fetchData function to include table rendering
async function fetchDataAndRender(url, containerId) {
  try {
    const data = await fetchData(url);
    renderTable(data, containerId);
    return data;
  } catch (error) {
    console.error("Error fetching and rendering data:", error);
    throw error;
  }
}

// Example usage:
/*
// GET request
fetchData('https://api.example.com/data')
    .then(data => console.log(data))
    .catch(error => console.error(error));

// POST request
const newData = { name: 'John', age: 30 };
postData('https://api.example.com/data', newData)
    .then(data => console.log(data))
    .catch(error => console.error(error));

// PUT request
const updatedData = { name: 'John Doe', age: 31 };
updateData('https://api.example.com/data/1', updatedData)
    .then(data => console.log(data))
    .catch(error => console.error(error));

// DELETE request
deleteData('https://api.example.com/data/1')
    .then(() => console.log('Data deleted successfully'))
    .catch(error => console.error(error));

// Assuming you have a div with id="dataContainer" in your HTML
fetchDataAndRender('https://api.example.com/data', 'dataContainer')
    .then(data => console.log('Data rendered successfully'))
    .catch(error => console.error(error));
*/
