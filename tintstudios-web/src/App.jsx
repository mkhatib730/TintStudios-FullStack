import React, { useEffect, useMemo, useState } from "react";
import "./App.css";
import { getServices, getBookings, createBooking, updateStatus } from "./api";

// Small calendar icon (inline SVG)
function CalendarIcon({ size = 18 }) {
    return (
        <svg
            width={size}
            height={size}
            viewBox="0 0 24 24"
            aria-hidden="true"
            focusable="false"
            className="calIcon"
        >
            <path
                d="M7 2a1 1 0 0 1 1 1v1h8V3a1 1 0 1 1 2 0v1h1.2A2.8 2.8 0 0 1 22 6.8v13.4A2.8 2.8 0 0 1 19.2 23H4.8A2.8 2.8 0 0 1 2 20.2V6.8A2.8 2.8 0 0 1 4.8 4H6V3a1 1 0 0 1 1-1Zm12.2 6H4.8c-.44 0-.8.36-.8.8v11.4c0 .44.36.8.8.8h14.4c.44 0 .8-.36.8-.8V8.8c0-.44-.36-.8-.8-.8ZM6 6h12V5.8c0-.44-.36-.8-.8-.8H16v1a1 1 0 1 1-2 0V5H10v1a1 1 0 1 1-2 0V5H6.8c-.44 0-.8.36-.8.8V6Z"
                fill="currentColor"
            />
        </svg>
    );
}

// Helpers
function toDateTimeLocalValue(date = new Date()) {
    const pad = (n) => String(n).padStart(2, "0");
    const yyyy = date.getFullYear();
    const mm = pad(date.getMonth() + 1);
    const dd = pad(date.getDate());
    const hh = pad(date.getHours());
    const min = pad(date.getMinutes());
    return `${yyyy}-${mm}-${dd}T${hh}:${min}`;
}

function formatNice(dateString) {
    if (!dateString) return "";
    const d = new Date(dateString);
    if (Number.isNaN(d.getTime())) return dateString;
    return d.toLocaleString([], {
        month: "short",
        day: "2-digit",
        year: "numeric",
        hour: "numeric",
        minute: "2-digit",
    });
}

export default function App() {
    const [services, setServices] = useState([]);
    const [bookings, setBookings] = useState([]);

    const [loading, setLoading] = useState(false);
    const [error, setError] = useState("");

    // ✅ Form state (empty by default)
    const [customerName, setCustomerName] = useState("");
    const [phone, setPhone] = useState("");
    const [email, setEmail] = useState("");

    const [serviceId, setServiceId] = useState("");
    const [scheduledLocal, setScheduledLocal] = useState(
        toDateTimeLocalValue(new Date())
    );
    const [notes, setNotes] = useState("");

    // load services once
    useEffect(() => {
        (async () => {
            try {
                const s = await getServices();
                setServices(s);

                // default dropdown to first service
                if (s?.length && !serviceId) setServiceId(String(s[0].id));
            } catch (e) {
                setError("Failed to load services.");
            }
        })();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    const refreshBookings = async () => {
        try {
            const b = await getBookings();
            setBookings(b);
        } catch (e) {
            setError("Failed to load bookings.");
        }
    };

    useEffect(() => {
        refreshBookings();
    }, []);

    const selectedService = useMemo(() => {
        return services.find((s) => String(s.id) === String(serviceId));
    }, [services, serviceId]);

    const onCreate = async (e) => {
        e.preventDefault();
        setError("");

        if (!customerName.trim()) {
            setError("Customer name is required.");
            return;
        }
        if (!serviceId) {
            setError("Please select a service.");
            return;
        }
        if (!scheduledLocal) {
            setError("Please choose a date/time.");
            return;
        }

        // datetime-local -> ISO string for backend
        const scheduledAtIso = new Date(scheduledLocal).toISOString();

        const payload = {
            customerName: customerName.trim(),
            phone: phone.trim() || null,
            email: email.trim() || null,
            serviceId: Number(serviceId),
            scheduledAt: scheduledAtIso,
            notes: notes.trim() || null,
        };

        setLoading(true);
        try {
            const res = await createBooking(payload);

            if (!res.ok) {
                const txt = await res.text();
                setError(`Request failed: ${res.status} ${res.statusText} — ${txt}`);
                setLoading(false);
                return;
            }

            await refreshBookings();

            // ✅ Clear form after successful create
            setCustomerName("");
            setPhone("");
            setEmail("");
            setNotes("");
            setScheduledLocal(toDateTimeLocalValue(new Date()));
            // keep serviceId selected
        } catch (e) {
            setError("Create failed.");
        } finally {
            setLoading(false);
        }
    };

    const setStatus = async (id, status) => {
        setError("");
        try {
            const res = await updateStatus(id, status);
            if (!res.ok) {
                const txt = await res.text();
                setError(`Request failed: ${res.status} ${res.statusText} — ${txt}`);
                return;
            }
            await refreshBookings();
        } catch (e) {
            setError("Status update failed.");
        }
    };

    return (
        <div className="page">
            <header className="header">
                <h1>Tint Studios Dashboard</h1>
                <p>Bookings + Status updates (Live)</p>
            </header>

            {error && <div className="errorBanner">Error: {error}</div>}

            <div className="grid">
                {/* LEFT */}
                <section className="card">
                    <h2>Create booking</h2>

                    <form onSubmit={onCreate} className="form">
                        <label className="field">
                            <div className="label">Customer Name</div>
                            <input
                                value={customerName}
                                onChange={(e) => setCustomerName(e.target.value)}
                                placeholder="Customer name"
                            />
                        </label>

                        <label className="field">
                            <div className="label">Phone</div>
                            <input
                                value={phone}
                                onChange={(e) => setPhone(e.target.value)}
                                placeholder="(optional)"
                            />
                        </label>

                        <label className="field">
                            <div className="label">Email</div>
                            <input
                                value={email}
                                onChange={(e) => setEmail(e.target.value)}
                                placeholder="(optional)"
                            />
                        </label>

                        <label className="field">
                            <div className="label">Service</div>
                            <select
                                value={serviceId}
                                onChange={(e) => setServiceId(e.target.value)}
                            >
                                {services.map((s) => (
                                    <option key={s.id} value={s.id}>
                                        {s.name} — ${s.basePrice} — {s.estimatedMinutes} min
                                    </option>
                                ))}
                            </select>
                        </label>

                        {/* schedule */}
                        <label className="field">
                            <div className="labelRow">
                                <div className="labelWithIcon">
                                    <CalendarIcon />
                                    <span>Scheduled</span>
                                </div>
                            </div>

                            <input
                                type="datetime-local"
                                value={scheduledLocal}
                                onChange={(e) => setScheduledLocal(e.target.value)}
                            />
                            <div className="hint">
                                {scheduledLocal
                                    ? `Selected: ${formatNice(
                                        new Date(scheduledLocal).toISOString()
                                    )}`
                                    : ""}
                            </div>
                        </label>

                        <label className="field">
                            <div className="label">Notes</div>
                            <input
                                value={notes}
                                onChange={(e) => setNotes(e.target.value)}
                                placeholder="(optional)"
                            />
                        </label>

                        <button className="btn btnGreen" type="submit" disabled={loading}>
                            {loading ? "Creating..." : "Create"}
                        </button>

                        {selectedService ? (
                            <div className="hint">
                                Selected: {selectedService.name} — ${selectedService.basePrice} —{" "}
                                {selectedService.estimatedMinutes} min
                            </div>
                        ) : null}
                    </form>
                </section>

                {/* RIGHT */}
                <section className="card">
                    <div className="cardTop">
                        <h2>Bookings</h2>
                        <button className="btn" type="button" onClick={refreshBookings}>
                            Refresh
                        </button>
                    </div>

                    <div className="list">
                        {bookings.map((b) => {
                            const customer = b.customer?.fullName ?? "(no customer)";
                            const service = b.service?.name ?? "(no service)";

                            return (
                                <div key={b.id} className="booking">
                                    <div className="booking-title">
                                        #{b.id} — {customer} — {service}
                                    </div>

                                    <div className="booking-meta">
                                        <div className="row">
                                            <span className="label">Scheduled:</span>
                                            <span className="value">{formatNice(b.scheduledAt)}</span>
                                        </div>

                                        {b.notes ? (
                                            <div className="row">
                                                <span className="label">Notes:</span>
                                                <span className="value">{b.notes}</span>
                                            </div>
                                        ) : null}

                                        <div className="row">
                                            <span className="label">Status:</span>
                                            <span className="status">{b.status}</span>
                                        </div>
                                    </div>

                                    <div className="status-actions">
                                        <button
                                            className="btn"
                                            type="button"
                                            onClick={() => setStatus(b.id, "InProgress")}
                                        >
                                            In Progress
                                        </button>
                                        <button
                                            className="btn"
                                            type="button"
                                            onClick={() => setStatus(b.id, "Completed")}
                                        >
                                            Completed
                                        </button>
                                        <button
                                            className="btn"
                                            type="button"
                                            onClick={() => setStatus(b.id, "Cancelled")}
                                        >
                                            Cancelled
                                        </button>
                                    </div>
                                </div>
                            );
                        })}

                        {!bookings.length && <div className="empty">No bookings yet.</div>}
                    </div>
                </section>
            </div>
        </div>
    );
}
