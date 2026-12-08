import { useState } from "react";
import { useNavigate } from "react-router-dom";
import "./LoginPage.css";

// Backend base URL — override with VITE_API_URL in frontend/overwatch-client/.env
const API_BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5089";

export default function LoginPage() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [errorMessage, setErrorMessage] = useState("");
    const navigate = useNavigate();

    const handleLogin = async (e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault(); // Prevent page reload on submit
        setErrorMessage("");

        try {
            const response = await fetch(`${API_BASE_URL}/api/auth/login`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "Authorization": `Bearer ${localStorage.getItem("token")}`
                },
                body: JSON.stringify({ email, password }),
            });

            if (response.status === 401) {
                localStorage.removeItem("token");
                navigate("/login");
            }

            if (response.ok) {
                const data = await response.json();
                localStorage.setItem("token", data.token);
                navigate("/home");
            } else {
                const errorData = await response.json().catch(() => ({}));
                setErrorMessage(errorData.message || "Invalid email or password.");
            }
        } catch (error) {
            console.error("Error logging in:", error);
            setErrorMessage("Network error. Please check your connection.");
        }
    };

    return (
        <div className="login-container">
            <div className="Login-page">
                <form className="Login-form" onSubmit={handleLogin}>
                    <h2>Welcome To Overwatch!</h2>
                    <h1>Login</h1>
                    <div className="Login-form-fields">
                        <label style={{ textAlign: "left" }} htmlFor="email">Email</label>
                        <input
                            id="email"
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            required
                        />
                        <label style={{ textAlign: "left" }} htmlFor="password">Password</label>
                        <input
                            id="password"
                            type="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            required
                        />
                    </div>
                    {errorMessage && <p className="error-message">{errorMessage}</p>}
                    <button className="login-button" type="submit">Login</button>
                    <p style={{ marginTop: 15 }}>not signed up?</p>
                    <button type="button" className="register-button" onClick={() => navigate("/register")}>
                        Register
                    </button>
                </form>
            </div>
        </div>
    );
}