import { useState } from "react";
import { useNavigate } from "react-router-dom";

const API_BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5089";

export default function RegisterPage() {
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [errorMessage, setErrorMessage] = useState("");
    const navigate = useNavigate();

    const handleRegister = async (e: React.SubmitEvent<HTMLFormElement>) => {
        e.preventDefault();
        setErrorMessage("");

        try {
            const response = await fetch(`${API_BASE_URL}/api/auth/register`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify({ email, password }),
            });

            if (response.ok) {
                navigate("/login");
            } else {
                const errorData = await response.json().catch(() => ({}));
                setErrorMessage(errorData.message || "Invalid email or password.");
            }
        } catch (error) {
            console.error("Error registering:", error);
            setErrorMessage("Network error. Please check your connection.");
        }
    };

    return (
        <div className="login-container">
            <div className="Login-page">
                <form className="Login-form" onSubmit={handleRegister}>
                    <h2>Welcome To Overwatch!</h2>
                    <h1>Register</h1>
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
                    <button className="register-button" type="submit">Register</button>
                </form>
            </div>
        </div>
    );
}