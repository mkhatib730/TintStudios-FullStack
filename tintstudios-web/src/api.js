const API = "https://localhost:7100/api";

export const getServices = () => fetch(`${API}/Services`).then(r => r.json());
export const getBookings = () => fetch(`${API}/Bookings`).then(r => r.json());

export const createBooking = (data) =>
fetch(`${API}/Bookings`, {
method: "POST",
headers: { "Content-Type": "application/json" },
body: JSON.stringify(data)
});

export const updateStatus = (id, status) =>
fetch(`${API}/Bookings/${id}/status/${status}`, { method: "PATCH" });
