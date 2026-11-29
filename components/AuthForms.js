"use client";

import { useRouter } from "next/navigation";
import { useState } from "react";
import { login, register } from "@/lib/api";

export default function AuthForms() {
  const router = useRouter();

  const [loginData, setLoginData] = useState({ username: "", password: "" });
  const [registerData, setRegisterData] = useState({ username: "", password: "" });
  const [loginMessage, setLoginMessage] = useState(null);
  const [registerMessage, setRegisterMessage] = useState(null);
  const [loginBusy, setLoginBusy] = useState(false);
  const [registerBusy, setRegisterBusy] = useState(false);

  async function handleLogin(event) {
    event.preventDefault();
    setLoginMessage(null);

    if (!loginData.username.trim() || !loginData.password) {
      setLoginMessage({ type: "error", text: "Vui lòng nhập tên đăng nhập và mật khẩu." });
      return;
    }

    setLoginBusy(true);
    try {
      await login(loginData.username.trim(), loginData.password);
      router.push("/tai-khoan");
    } catch (error) {
      let text = error.message;
      if (error.status === 401) text = "Sai tài khoản hoặc mật khẩu.";
      setLoginMessage({ type: "error", text });
    } finally {
      setLoginBusy(false);
    }
  }

  async function handleRegister(event) {
    event.preventDefault();
    setRegisterMessage(null);

    if (!registerData.username.trim() || !registerData.password) {
      setRegisterMessage({ type: "error", text: "Vui lòng nhập tên đăng nhập và mật khẩu." });
      return;
    }

    setRegisterBusy(true);
    try {
      await register(registerData.username.trim(), registerData.password);
      setRegisterMessage({
        type: "success",
        text: "Đăng ký thành công. Bạn có thể đăng nhập ngay.",
      });
      setRegisterData({ username: "", password: "" });
    } catch (error) {
      let text = error.message;
      if (error.status === 409) text = "Tài khoản đã tồn tại.";
      setRegisterMessage({ type: "error", text });
    } finally {
      setRegisterBusy(false);
    }
  }

  return (
    <div className="auth-grid">
      <section className="auth-card">
        <div className="auth-card-head">
          <span className="auth-icon">⚔️</span>
          <h2>Đăng nhập</h2>
          <p>Tiếp tục hành trình của bạn.</p>
        </div>

        <form onSubmit={handleLogin} className="form-stack">
          <label htmlFor="login-username">Tên đăng nhập</label>
          <input
            id="login-username"
            name="username"
            type="text"
            autoComplete="username"
            placeholder="Nhập tên đăng nhập"
            value={loginData.username}
            onChange={(e) =>
              setLoginData({ ...loginData, username: e.target.value })
            }
          />

          <label htmlFor="login-password">Mật khẩu</label>
          <input
            id="login-password"
            name="password"
            type="password"
            autoComplete="current-password"
            placeholder="Nhập mật khẩu"
            value={loginData.password}
            onChange={(e) =>
              setLoginData({ ...loginData, password: e.target.value })
            }
          />

          {loginMessage && (
            <p className={`form-message ${loginMessage.type}`} role="status">
              {loginMessage.text}
            </p>
          )}

          <button type="submit" className="btn btn-gold btn-full" disabled={loginBusy}>
            {loginBusy ? "Đang đăng nhập..." : "Đăng nhập"}
          </button>
        </form>
      </section>

      <section className="auth-card">
        <div className="auth-card-head">
          <span className="auth-icon">✨</span>
          <h2>Đăng ký</h2>
          <p>Tạo tài khoản mới, bắt đầu từ Level 1.</p>
        </div>

        <form onSubmit={handleRegister} className="form-stack">
          <label htmlFor="register-username">Tên đăng nhập</label>
          <input
            id="register-username"
            name="username"
            type="text"
            autoComplete="username"
            placeholder="Tối thiểu 3 ký tự"
            value={registerData.username}
            onChange={(e) =>
              setRegisterData({ ...registerData, username: e.target.value })
            }
          />

          <label htmlFor="register-password">Mật khẩu</label>
          <input
            id="register-password"
            name="password"
            type="password"
            autoComplete="new-password"
            placeholder="Tối thiểu 6 ký tự"
            value={registerData.password}
            onChange={(e) =>
              setRegisterData({ ...registerData, password: e.target.value })
            }
          />

          {registerMessage && (
            <p className={`form-message ${registerMessage.type}`} role="status">
              {registerMessage.text}
            </p>
          )}

          <button
            type="submit"
            className="btn btn-outline btn-full"
            disabled={registerBusy}
          >
            {registerBusy ? "Đang đăng ký..." : "Tạo tài khoản"}
          </button>
        </form>
      </section>
    </div>
  );
}
