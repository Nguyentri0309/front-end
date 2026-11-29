// ============================================================
// FRONTEND - gop toan bo source Next.js tu thu muc fe-game
// Cac doan duoi day LA MA JS that, giay nguyen.
// De chay: doi ten thanh frontend.js roi tach theo cac comment
// "=== FILE:" (vi JS khong the nam trong file .cs duoc bien dich).
// Thu tu gop: lib/api.js -> components -> app pages -> layout -> css.
// ============================================================

// === FILE: fe-game/.env.example ============================
// NEXT_PUBLIC_API_URL=http://localhost:5086

// === FILE: fe-game/lib/api.js ==============================
const API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5086";

const TOKEN_KEY = "fe_game_token";
const USERNAME_KEY = "fe_game_username";

export function getToken() {
  if (typeof window === "undefined") return null;
  return window.localStorage.getItem(TOKEN_KEY);
}

export function getUsername() {
  if (typeof window === "undefined") return null;
  return window.localStorage.getItem(USERNAME_KEY);
}

export function saveSession(token, username) {
  window.localStorage.setItem(TOKEN_KEY, token);
  window.localStorage.setItem(USERNAME_KEY, username);
}

export function clearSession() {
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.removeItem(USERNAME_KEY);
}

function handleUnauthorized() {
  clearSession();
  if (typeof window !== "undefined") {
    window.location.assign(new URL("/dang-nhap", window.location.origin).href);
  }
}

async function request(path, options = {}, auth = false) {
  const headers = { "Content-Type": "application/json", ...options.headers };

  if (auth) {
    const token = getToken();
    if (!token) {
      handleUnauthorized();
      throw new Error("Chưa đăng nhập");
    }
    headers.Authorization = `Bearer ${token}`;
  }

  let response;
  try {
    response = await fetch(`${API_URL}${path}`, { ...options, headers });
  } catch {
    throw new Error("Không kết nối được API");
  }

  if (response.status === 401) {
    if (auth) {
      handleUnauthorized();
      throw new Error("Phiên đăng nhập hết hạn");
    }
    const error = new Error("Sai tài khoản hoặc mật khẩu");
    error.status = 401;
    throw error;
  }

  if (!response.ok) {
    let message = "Có lỗi xảy ra";
    try {
      const data = await response.json();
      if (data && data.message) message = data.message;
    } catch {
      // Giữ message mặc định khi API không trả JSON.
    }
    const error = new Error(message);
    error.status = response.status;
    throw error;
  }

  if (response.status === 204) return null;
  return response.json();
}

export async function register(username, password) {
  return request("/api/auth/register", {
    method: "POST",
    body: JSON.stringify({ username, password }),
  });
}

export async function login(username, password) {
  const data = await request("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({ username, password }),
  });
  saveSession(data.token, data.username);
  return data;
}

export async function getCharacters() {
  return request("/api/characters", { method: "GET" }, true);
}

export async function createCharacter(name, characterClass) {
  return request(
    "/api/characters",
    { method: "POST", body: JSON.stringify({ name, class: characterClass }) },
    true,
  );
}

export async function deleteCharacter(id) {
  return request(`/api/characters/${id}`, { method: "DELETE" }, true);
}

// === FILE: fe-game/components/SiteHeader.js =================
"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useSyncExternalStore } from "react";
import { getUsername } from "@/lib/api";

const subscribe = () => () => {};

export default function SiteHeader() {
  const pathname = usePathname();
  const username = useSyncExternalStore(
    subscribe,
    getUsername,
    () => null,
  );

  return (
    <header className="site-header">
      <div className="container header-inner">
        <Link href="/" className="brand" aria-label="Aetheria — Trang chủ">
          <span className="brand-mark">✦</span>
          <span className="brand-name">AETHERIA</span>
        </Link>

        <nav className="main-nav" aria-label="Điều hướng chính">
          <Link href="/" className={pathname === "/" ? "active" : ""}>
            Giới thiệu
          </Link>
          <Link href="/dang-nhap" className={pathname === "/dang-nhap" ? "active" : ""}>
            Đăng nhập
          </Link>
          <Link href="/tai-khoan" className={pathname === "/tai-khoan" ? "active" : ""}>
            Tài khoản
          </Link>
          <Link href="/nguon-anh" className={pathname === "/nguon-anh" ? "active" : ""}>
            Nguồn ảnh
          </Link>
        </nav>

        <div className="header-action">
          {username ? (
            <Link href="/tai-khoan" className="btn btn-ghost btn-small">
              👤 {username}
            </Link>
          ) : (
            <Link href="/dang-nhap" className="btn btn-gold btn-small">
              Chơi ngay
            </Link>
          )}
        </div>
      </div>
    </header>
  );
}

// === FILE: fe-game/components/SiteFooter.js ================
import Link from "next/link";

export default function SiteFooter() {
  return (
    <footer className="site-footer">
      <div className="container footer-inner">
        <p>
          <span className="brand-mark">✦</span> Aetheria — Vương quốc Huyền thoại.
        </p>
        <p>
          Đồ án GAM106 · <Link href="/nguon-anh">Nguồn ảnh &amp; giấy phép</Link>
        </p>
      </div>
    </footer>
  );
}

// === FILE: fe-game/components/AuthForms.js ==================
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

// === FILE: fe-game/components/AccountDashboard.js ==========
"use client";

import { useRouter } from "next/navigation";
import { useCallback, useEffect, useSyncExternalStore, useState } from "react";
import {
  clearSession,
  createCharacter,
  deleteCharacter,
  getCharacters,
  getUsername,
} from "@/lib/api";

const CLASSES = ["Warrior", "Mage", "Archer"];

const subscribe = () => () => {};

export default function AccountDashboard() {
  const router = useRouter();

  const username = useSyncExternalStore(
    subscribe,
    getUsername,
    () => null,
  );
  const [characters, setCharacters] = useState([]);
  const [status, setStatus] = useState("loading");
  const [loadError, setLoadError] = useState("");

  const [name, setName] = useState("");
  const [characterClass, setCharacterClass] = useState("Warrior");
  const [formMessage, setFormMessage] = useState(null);
  const [creating, setCreating] = useState(false);
  const [deletingId, setDeletingId] = useState(null);

  const logout = useCallback(() => {
    clearSession();
    router.push("/dang-nhap");
  }, [router]);

  const loadCharacters = useCallback(async () => {
    setLoadError("");
    try {
      const data = await getCharacters();
      setCharacters(data);
      setStatus(data.length === 0 ? "empty" : "ready");
    } catch (error) {
      if (error.message === "Phiên đăng nhập hết hạn") {
        logout();
        return;
      }
      setLoadError(error.message);
      setStatus("error");
    }
  }, [logout]);

  useEffect(() => {
    if (!getUsername()) {
      router.push("/dang-nhap");
      return;
    }
    queueMicrotask(loadCharacters);
  }, [router, loadCharacters]);

  async function handleCreate(event) {
    event.preventDefault();
    setFormMessage(null);

    const trimmed = name.trim();
    if (trimmed.length < 2 || trimmed.length > 50) {
      setFormMessage({ type: "error", text: "Tên nhân vật phải từ 2 đến 50 ký tự." });
      return;
    }

    setCreating(true);
    try {
      await createCharacter(trimmed, characterClass);
      setName("");
      setCharacterClass("Warrior");
      setFormMessage({ type: "success", text: `Đã tạo nhân vật "${trimmed}".` });
      await loadCharacters();
    } catch (error) {
      if (error.message === "Phiên đăng nhập hết hạn") {
        logout();
        return;
      }
      setFormMessage({ type: "error", text: error.message });
    } finally {
      setCreating(false);
    }
  }

  async function handleDelete(character) {
    const confirmed = window.confirm(
      `Bạn có chắc muốn xóa nhân vật "${character.name}"? Hành động này không thể hoàn tác.`,
    );
    if (!confirmed) return;

    setDeletingId(character.id);
    try {
      await deleteCharacter(character.id);
      const remaining = characters.filter((c) => c.id !== character.id);
      setCharacters(remaining);
      setStatus(remaining.length === 0 ? "empty" : "ready");
      setFormMessage({ type: "success", text: `Đã xóa nhân vật "${character.name}".` });
    } catch (error) {
      if (error.message === "Phiên đăng nhập hết hạn") {
        logout();
        return;
      }
      setFormMessage({ type: "error", text: error.message });
    } finally {
      setDeletingId(null);
    }
  }

  return (
    <section className="section account-page">
      <div className="container">
        <div className="account-head">
          <div>
            <p className="eyebrow">KHU VỰC CÁ NHÂN</p>
            <h1>
              Xin chào, <span className="gold-text">{username || "..."}</span>
            </h1>
            <p className="muted">Quản lý đội ngũ anh hùng của bạn tại Aetheria.</p>
          </div>
          <button type="button" className="btn btn-outline" onClick={logout}>
            Đăng xuất
          </button>
        </div>

        <div className="account-grid">
          <section className="panel">
            <div className="panel-head">
              <h2>Tạo nhân vật mới</h2>
              <p>Mỗi tài khoản có thể sở hữu nhiều nhân vật.</p>
            </div>

            <form onSubmit={handleCreate} className="form-stack">
              <label htmlFor="char-name">Tên nhân vật</label>
              <input
                id="char-name"
                name="name"
                type="text"
                placeholder="Từ 2 đến 50 ký tự"
                value={name}
                onChange={(e) => setName(e.target.value)}
              />

              <label htmlFor="char-class">Lớp nhân vật</label>
              <select
                id="char-class"
                name="class"
                value={characterClass}
                onChange={(e) => setCharacterClass(e.target.value)}
              >
                {CLASSES.map((option) => (
                  <option key={option} value={option}>
                    {option}
                  </option>
                ))}
              </select>

              {formMessage && (
                <p className={`form-message ${formMessage.type}`} role="status">
                  {formMessage.text}
                </p>
              )}

              <button type="submit" className="btn btn-gold btn-full" disabled={creating}>
                {creating ? "Đang tạo..." : "Tạo nhân vật"}
              </button>
            </form>
          </section>

          <section className="panel">
            <div className="panel-head panel-head-row">
              <div>
                <h2>Danh sách nhân vật</h2>
                <p>Cấp độ và sinh lực được cập nhật tự động.</p>
              </div>
              <button
                type="button"
                className="btn btn-ghost btn-small"
                onClick={loadCharacters}
                disabled={status === "loading"}
              >
                Làm mới
              </button>
            </div>

            {status === "loading" && (
              <div className="state-box" role="status">
                <span className="spinner" /> Đang tải danh sách nhân vật...
              </div>
            )}

            {status === "error" && (
              <div className="state-box error" role="alert">
                <p>Không tải được danh sách nhân vật.</p>
                <p className="muted">{loadError}</p>
                <button type="button" className="btn btn-outline btn-small" onClick={loadCharacters}>
                  Thử lại
                </button>
              </div>
            )}

            {status === "empty" && (
              <div className="state-box empty" role="status">
                <span className="state-icon">📜</span>
                <p>Chưa có nhân vật nào.</p>
                <p className="muted">Hãy tạo nhân vật đầu tiên bên trái để bắt đầu.</p>
              </div>
            )}

            {status === "ready" && (
              <div className="table-wrap">
                <table className="character-table">
                  <thead>
                    <tr>
                      <th>ID</th>
                      <th>Tên nhân vật</th>
                      <th>Lớp</th>
                      <th>Cấp</th>
                      <th>HP</th>
                      <th>Hành động</th>
                    </tr>
                  </thead>
                  <tbody>
                    {characters.map((character) => (
                      <tr key={character.id}>
                        <td className="muted">#{character.id}</td>
                        <td className="char-name-cell">{character.name}</td>
                        <td>
                          <span className={`class-badge ${character.Class?.toLowerCase() || ""}`}>
                            {character.Class}
                          </span>
                        </td>
                        <td>{character.Level}</td>
                        <td>{character.Hp}</td>
                        <td>
                          <button
                            type="button"
                            className="btn btn-danger btn-small"
                            onClick={() => handleDelete(character)}
                            disabled={deletingId === character.id}
                          >
                            {deletingId === character.id ? "Đang xóa..." : "Xóa"}
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </div>
      </div>
    </section>
  );
}

// === FILE: fe-game/app/layout.js ============================
import "./globals.css";
import SiteHeader from "@/components/SiteHeader";
import SiteFooter from "@/components/SiteFooter";

export const metadata = {
  title: "Aetheria — Vương quốc Huyền thoại",
  description:
    "Website giới thiệu và quản lý nhân vật RPG Aetheria. Tạo tài khoản, chọn lớp nhân vật và bắt đầu hành trình.",
};

export default function RootLayout({ children }) {
  return (
    <html lang="vi">
      <body>
        <div className="site-shell">
          <SiteHeader />
          <main className="site-main">{children}</main>
          <SiteFooter />
        </div>
      </body>
    </html>
  );
}

// === FILE: fe-game/app/page.js ==============================
import Image from "next/image";
import Link from "next/link";

const classes = [
  {
    name: "Warrior",
    vietnamese: "Chiến binh",
    image: "/images/warrior.svg",
    description:
      "Tiên phong trên chiến trường. Ao giáp thép, sức sống cao, khả năng chịu đựng vượt trội.",
    stats: ["Sức mạnh ★★★★★", "Phòng thủ ★★★★★", "Ma thuật ★★"],
  },
  {
    name: "Mage",
    vietnamese: "Pháp sư",
    image: "/images/mage.svg",
    description:
      "Bậc thầy ma thuật cổ đại. Pháp thuật tấn công mạnh, điều khiển rune và không gian.",
    stats: ["Ma thuật ★★★★★", "Tầm xa ★★★★★", "Phòng thủ ★★"],
  },
  {
    name: "Archer",
    vietnamese: "Cung thủ",
    image: "/images/archer.svg",
    description:
      "Sinh ra giữa rừng sâu. Tốc độ, độ chính xác và khả năng né tránh tuyệt đối.",
    stats: ["Tốc độ ★★★★★", "Chính xác ★★★★★", "Sức mạnh ★★★"],
  },
];

export default function HomePage() {
  return (
    <>
      <section className="hero">
        <Image
          src="/images/hero.svg"
          alt="Vương quốc Aetheria với thành trì bay và ánh sáng tím vàng"
          fill
          priority
          className="hero-bg"
          sizes="100vw"
        />
        <div className="hero-overlay" />
        <div className="container hero-content">
          <p className="eyebrow">MMORPG · HÀNH TRÌNH BẮT ĐẦU</p>
          <h1>
            AETHERIA
            <span>Vương quốc Huyền thoại</span>
          </h1>
          <p className="hero-lead">
            Bước vào thế giới nơi phép thuật và thép cùng tồn tại. Xây dựng anh hùng,
            khám phá lãnh địa bị lãng quên và viết tiếp huyền thoại của riêng bạn.
          </p>
          <div className="hero-actions">
            <Link href="/dang-nhap" className="btn btn-gold btn-large">
              Tạo tài khoản
            </Link>
            <Link href="#gioi-thieu" className="btn btn-outline btn-large">
              Khám phá thế giới
            </Link>
          </div>
        </div>
      </section>

      <section id="gioi-thieu" className="section">
        <div className="container world-intro">
          <div className="section-heading">
            <p className="eyebrow">THẾ GIỚI GAME</p>
            <h2>Vùng đất của ánh sáng và bóng tối</h2>
          </div>
          <p className="section-lead">
            Aetheria từng là trung tâm của một đế chế ma thuật huy hoàng. Sau &ldquo;Đại
            Rạn Nứt&rdquo;, các lãnh địa bị tách rời, những tàn tích trôi lơ lửng giữa
            tầng không, và sức mạnh cổ đại đang thức tỉnh.
          </p>
          <div className="feature-grid">
            <article className="feature-card">
              <span className="feature-icon">⚔️</span>
              <h3>Combat đậm tính chiến thuật</h3>
              <p>Kết hợp kỹ năng, vị trí và thời điểm để làm chủ từng trận đấu.</p>
            </article>
            <article className="feature-card">
              <span className="feature-icon">🏰</span>
              <h3>Thế giới mở rộng lớn</h3>
              <p>Hành trình qua rừng cổ, thành trì bay và hẻm núi ma thuật.</p>
            </article>
            <article className="feature-card">
              <span className="feature-icon">✨</span>
              <h3>Phát triển không giới hạn</h3>
              <p>Nâng cấp chỉ số, mài giũa kỹ năng và định hình phong cách riêng.</p>
            </article>
          </div>
        </div>
      </section>

      <section className="section section-alt">
        <div className="container">
          <div className="section-heading">
            <p className="eyebrow">CHỌN LỚP NHÂN VẬT</p>
            <h2>Ba con đường, một huyền thoại</h2>
          </div>
          <div className="class-grid">
            {classes.map((item) => (
              <article key={item.name} className="class-card">
                <div className="class-image">
                  <Image
                    src={item.image}
                    alt={`Minh họa lớp nhân vật ${item.name} — ${item.vietnamese}`}
                    fill
                    sizes="(max-width: 768px) 100vw, 33vw"
                  />
                </div>
                <div className="class-body">
                  <h3>
                    {item.name} <small>{item.vietnamese}</small>
                  </h3>
                  <p>{item.description}</p>
                  <ul className="stat-list">
                    {item.stats.map((stat) => (
                      <li key={stat}>{stat}</li>
                    ))}
                  </ul>
                </div>
              </article>
            ))}
          </div>
        </div>
      </section>

      <section className="section">
        <div className="container stats-section">
          <div className="section-heading">
            <p className="eyebrow">CHỈ SỐ NHÂN VẬT</p>
            <h2>Mỗi nhân vật là một câu chuyện</h2>
          </div>
          <div className="stats-grid">
            <div className="stat-box">
              <strong>Cấp độ</strong>
              <span>Bắt đầu từ Level 1. Tích lũy kinh nghiệm qua từng thử thách.</span>
            </div>
            <div className="stat-box">
              <strong>HP</strong>
              <span>100 sinh lực khởi đầu. Sinh lực càng cao, khả năng sống sót càng lớn.</span>
            </div>
            <div className="stat-box">
              <strong>Lớp</strong>
              <span>Warrior, Mage hoặc Archer. Mỗi lớp mang một lối chơi riêng.</span>
            </div>
          </div>
        </div>
      </section>

      <section className="section section-alt">
        <div className="container start-section">
          <div className="section-heading">
            <p className="eyebrow">BẮT ĐẦU CHƠI</p>
            <h2>Bốn bước để trở thành anh hùng</h2>
          </div>
          <ol className="steps">
            <li>
              <span>1</span>
              <div>
                <h3>Đăng ký tài khoản</h3>
                <p>Tạo tên đăng nhập và mật khẩu chỉ trong vài giây.</p>
              </div>
            </li>
            <li>
              <span>2</span>
              <div>
                <h3>Đăng nhập</h3>
                <p>Phiên đăng nhập được bảo vệ bằng JWT, an toàn và tiện lợi.</p>
              </div>
            </li>
            <li>
              <span>3</span>
              <div>
                <h3>Tạo nhân vật</h3>
                <p>Đặt tên, chọn lớp Warrior, Mage hoặc Archer.</p>
              </div>
            </li>
            <li>
              <span>4</span>
              <div>
                <h3>Quản lý đội ngũ</h3>
                <p>Xem danh sách nhân vật và xóa những nhân vật bạn không còn dùng.</p>
              </div>
            </li>
          </ol>
          <div className="center-action">
            <Link href="/dang-nhap" className="btn btn-gold btn-large">
              Tạo tài khoản ngay
            </Link>
          </div>
        </div>
      </section>
    </>
  );
}

// === FILE: fe-game/app/dang-nhap/page.js ====================
import AuthForms from "@/components/AuthForms";

export const metadata = {
  title: "Đăng nhập / Đăng ký — Aetheria",
};

export default function DangNhapPage() {
  return (
    <section className="section auth-page">
      <div className="container">
        <div className="section-heading center">
          <p className="eyebrow">CỔNG VÀO AETHERIA</p>
          <h1>Đăng nhập hoặc tạo tài khoản</h1>
          <p className="section-lead">
            Đăng nhập để quản lý nhân vật. Chưa có tài khoản?Đăng ký miễn phí bên cạnh.
          </p>
        </div>
        <AuthForms />
      </div>
    </section>
  );
}

// === FILE: fe-game/app/tai-khoan/page.js ====================
import AccountDashboard from "@/components/AccountDashboard";

export const metadata = {
  title: "Tài khoản — Aetheria",
};

export default function TaiKhoanPage() {
  return <AccountDashboard />;
}

// === FILE: fe-game/app/nguon-anh/page.js ====================
import Image from "next/image";

export const metadata = {
  title: "Nguồn ảnh & Giấy phép — Aetheria",
};

const images = [
  {
    file: "/images/hero.svg",
    name: "Ảnh nền trang chủ (hero)",
    author: "Nguyễn Tri Thịnh — tự thiết kế cho đồ án này",
    source: "Tạo mới tại thư mục fe-game/public/images/ bằng mã SVG",
    license: "CC0 1.0 Universal — sử dụng tự do, không yêu cầu ghi công",
    alt: "Vùng đất fantasy với thành trì bay và ánh sáng tím vàng",
  },
  {
    file: "/images/warrior.svg",
    name: "Minh họa lớp Warrior",
    author: "Nguyễn Tri Thịnh — tự thiết kế cho đồ án này",
    source: "Tạo mới tại thư mục fe-game/public/images/ bằng mã SVG",
    license: "CC0 1.0 Universal — sử dụng tự do, không yêu cầu ghi công",
    alt: "Chiến binh mặc áo giáp sắt có viền vàng",
  },
  {
    file: "/images/mage.svg",
    name: "Minh họa lớp Mage",
    author: "Nguyễn Tri Thịnh — tự thiết kế cho đồ án này",
    source: "Tạo mới tại thư mục fe-game/public/images/ bằng mã SVG",
    license: "CC0 1.0 Universal — sử dụng tự do, không yêu cầu ghi công",
    alt: "Pháp sư triệu hồi vòng tròn ma thuật màu tím",
  },
  {
    file: "/images/archer.svg",
    name: "Minh họa lớp Archer",
    author: "Nguyễn Tri Thịnh — tự thiết kế cho đồ án này",
    source: "Tạo mới tại thư mục fe-game/public/images/ bằng mã SVG",
    license: "CC0 1.0 Universal — sử dụng tự do, không yêu cầu ghi công",
    alt: "Cung thủ trong rừng với cây cung vàng phát sáng",
  },
];

export default function NguonAnhPage() {
  return (
    <section className="section">
      <div className="container">
        <div className="section-heading">
          <p className="eyebrow">MINH BẠCH NỘI DUNG</p>
          <h1>Nguồn ảnh &amp; giấy phép</h1>
          <p className="section-lead">
            Tất cả hình ảnh trên website đều do tác giả đồ án tự thiết kế. Không sử dụng
            ảnh tìm trên mạng, không vi phạm bản quyền của bên thứ ba.
          </p>
        </div>

        <div className="license-grid">
          {images.map((image) => (
            <article key={image.file} className="license-card">
              <div className="license-preview">
                <Image src={image.file} alt={image.alt} fill sizes="(max-width: 768px) 100vw, 33vw" />
              </div>
              <div className="license-body">
                <h2>{image.name}</h2>
                <dl>
                  <dt>Nguồn</dt>
                  <dd>{image.source}</dd>
                  <dt>Tác giả</dt>
                  <dd>{image.author}</dd>
                  <dt>Giấy phép</dt>
                  <dd>{image.license}</dd>
                </dl>
              </div>
            </article>
          ))}
        </div>

        <div className="license-note">
          <h2>Giấy phép CC0 1.0 Universal là gì?</h2>
          <p>
            CC0 là công cụ của Creative Commons cho phép tác giả từ bỏ toàn bộ quyền
            tác giả. Mọi người được phép sao chép, chỉnh sửa, phân phối và sử dụng ảnh
            cho mục đích thương mại hoặc phi thương mại mà không cần xin phép hay ghi
            công. Xem chi tiết tại{" "}
            <a href="https://creativecommons.org/publicdomain/zero/1.0/" target="_blank" rel="noreferrer">
              creativecommons.org/publicdomain/zero/1.0/
            </a>
            .
          </p>
        </div>
      </div>
    </section>
  );
}

// === FILE: fe-game/app/globals.css ==========================
// :root {
//   --bg: #0a0713;
//   --bg-alt: #110a20;
//   --panel: #171029;
//   --panel-2: #1e1533;
//   --border: #382451;
//   --gold: #e8bc6a;
//   --gold-strong: #f6d789;
//   --purple: #a766d8;
//   --text: #f2ebfa;
//   --muted: #a99cbd;
//   --danger: #e06a7a;
//   --success: #7ad6a0;
//   --radius: 16px;
//   --shadow: 0 18px 50px rgba(0, 0, 0, 0.45);
// }
// 
// * {
//   box-sizing: border-box;
// }
// 
// html {
//   scroll-behavior: smooth;
// }
// 
// body {
//   margin: 0;
//   background: var(--bg);
//   color: var(--text);
//   font-family: "Segoe UI", Roboto, Helvetica, Arial, sans-serif;
//   line-height: 1.6;
//   -webkit-font-smoothing: antialiased;
// }
// 
// a {
//   color: inherit;
//   text-decoration: none;
// }
// 
// h1,
// h2,
// h3 {
//   margin: 0 0 0.5em;
//   line-height: 1.2;
//   font-family: Georgia, "Times New Roman", serif;
//   letter-spacing: 0.02em;
// }
// 
// h1 {
//   font-size: clamp(2.2rem, 5vw, 3.6rem);
// }
// 
// h2 {
//   font-size: clamp(1.7rem, 3.5vw, 2.5rem);
// }
// 
// p {
//   margin: 0 0 1rem;
// }
// 
// .site-shell {
//   min-height: 100vh;
//   display: flex;
//   flex-direction: column;
// }
// 
// .site-main {
//   flex: 1;
// }
// 
// .container {
//   width: min(1180px, calc(100% - 2.5rem));
//   margin: 0 auto;
// }
// 
// .muted {
//   color: var(--muted);
// }
// 
// .gold-text {
//   color: var(--gold);
// }
// 
// .center {
//   text-align: center;
// }
// 
// /* Header */
// .site-header {
//   position: sticky;
//   top: 0;
//   z-index: 50;
//   background: rgba(10, 7, 19, 0.88);
//   backdrop-filter: blur(14px);
//   border-bottom: 1px solid var(--border);
// }
// 
// .header-inner {
//   display: flex;
//   align-items: center;
//   justify-content: space-between;
//   gap: 1rem;
//   min-height: 72px;
// }
// 
// .brand {
//   display: inline-flex;
//   align-items: center;
//   gap: 0.55rem;
//   font-weight: 800;
//   letter-spacing: 0.18em;
//   font-size: 1.05rem;
// }
// 
// .brand-mark {
//   color: var(--gold);
//   font-size: 1.4rem;
// }
// 
// .main-nav {
//   display: flex;
//   gap: 1.5rem;
//   font-size: 0.92rem;
// }
// 
// .main-nav a {
//   color: var(--muted);
//   padding: 0.4rem 0;
//   border-bottom: 2px solid transparent;
//   transition: color 0.2s ease, border-color 0.2s ease;
// }
// 
// .main-nav a:hover,
// .main-nav a.active {
//   color: var(--gold-strong);
//   border-color: var(--gold);
// }
// 
// /* Buttons */
// .btn {
//   display: inline-flex;
//   align-items: center;
//   justify-content: center;
//   gap: 0.4rem;
//   border: 1px solid transparent;
//   border-radius: 10px;
//   padding: 0.75rem 1.4rem;
//   font-size: 0.95rem;
//   font-weight: 700;
//   cursor: pointer;
//   transition: transform 0.18s ease, box-shadow 0.18s ease, background 0.18s ease, border-color 0.18s ease;
// }
// 
// .btn:hover:not(:disabled) {
//   transform: translateY(-2px);
// }
// 
// .btn:disabled {
//   opacity: 0.6;
//   cursor: not-allowed;
// }
// 
// .btn-small {
//   padding: 0.45rem 0.9rem;
//   font-size: 0.85rem;
// }
// 
// .btn-large {
//   padding: 0.95rem 1.8rem;
//   font-size: 1.05rem;
// }
// 
// .btn-full {
//   width: 100%;
// }
// 
// .btn-gold {
//   background: linear-gradient(135deg, var(--gold-strong), #c98a3c);
//   color: #241304;
//   box-shadow: 0 8px 24px rgba(232, 188, 106, 0.22);
// }
// 
// .btn-gold:hover:not(:disabled) {
//   box-shadow: 0 12px 30px rgba(232, 188, 106, 0.38);
// }
// 
// .btn-outline {
//   background: transparent;
//   border-color: var(--gold);
//   color: var(--gold-strong);
// }
// 
// .btn-outline:hover:not(:disabled) {
//   background: rgba(232, 188, 106, 0.12);
// }
// 
// .btn-ghost {
//   background: var(--panel-2);
//   border-color: var(--border);
//   color: var(--text);
// }
// 
// .btn-ghost:hover:not(:disabled) {
//   border-color: var(--purple);
// }
// 
// .btn-danger {
//   background: rgba(224, 106, 122, 0.14);
//   border-color: rgba(224, 106, 122, 0.55);
//   color: var(--danger);
// }
// 
// .btn-danger:hover:not(:disabled) {
//   background: rgba(224, 106, 122, 0.28);
// }
// 
// /* Hero */
// .hero {
//   position: relative;
//   min-height: min(760px, 88vh);
//   display: flex;
//   align-items: center;
//   overflow: hidden;
// }
// 
// .hero-bg {
//   object-fit: cover;
//   object-position: center;
//   z-index: 0;
// }
// 
// .hero-overlay {
//   position: absolute;
//   inset: 0;
//   z-index: 1;
//   background: linear-gradient(90deg, rgba(8, 5, 16, 0.92) 0%, rgba(8, 5, 16, 0.65) 45%, rgba(8, 5, 16, 0.25) 100%),
//     linear-gradient(0deg, var(--bg) 0%, transparent 28%);
// }
// 
// .hero-content {
//   position: relative;
//   z-index: 2;
//   max-width: 760px;
//   padding: 5rem 0;
// }
// 
// .hero h1 span {
//   display: block;
//   font-size: clamp(1.1rem, 2.5vw, 1.6rem);
//   color: var(--gold);
//   letter-spacing: 0.22em;
//   margin-top: 0.6rem;
//   font-family: inherit;
//   font-weight: 600;
// }
// 
// .eyebrow {
//   color: var(--gold);
//   font-size: 0.78rem;
//   font-weight: 800;
//   letter-spacing: 0.28em;
//   text-transform: uppercase;
//   margin-bottom: 0.9rem;
// }
// 
// .hero-lead {
//   font-size: 1.12rem;
//   color: #ddd2ee;
//   max-width: 620px;
// }
// 
// .hero-actions {
//   display: flex;
//   flex-wrap: wrap;
//   gap: 1rem;
//   margin-top: 2rem;
// }
// 
// /* Sections */
// .section {
//   padding: 5rem 0;
// }
// 
// .section-alt {
//   background: var(--bg-alt);
//   border-top: 1px solid rgba(167, 102, 216, 0.12);
//   border-bottom: 1px solid rgba(167, 102, 216, 0.12);
// }
// 
// .section-heading {
//   margin-bottom: 2.2rem;
// }
// 
// .section-heading.center {
//   text-align: center;
// }
// 
// .section-lead {
//   max-width: 760px;
//   color: var(--muted);
//   font-size: 1.05rem;
// }
// 
// .section-heading.center .section-lead {
//   margin-left: auto;
//   margin-right: auto;
// }
// 
// .feature-grid,
// .class-grid,
// .stats-grid,
// .license-grid {
//   display: grid;
//   gap: 1.4rem;
// }
// 
// .feature-grid,
// .stats-grid {
//   grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
// }
// 
// .feature-card,
// .stat-box,
// .panel,
// .auth-card,
// .license-card {
//   background: linear-gradient(160deg, var(--panel), var(--bg-alt));
//   border: 1px solid var(--border);
//   border-radius: var(--radius);
//   box-shadow: var(--shadow);
// }
// 
// .feature-card {
//   padding: 1.8rem;
//   transition: transform 0.2s ease, border-color 0.2s ease;
// }
// 
// .feature-card:hover {
//   transform: translateY(-4px);
//   border-color: var(--gold);
// }
// 
// .feature-icon {
//   display: inline-block;
//   font-size: 2rem;
//   margin-bottom: 0.8rem;
// }
// 
// .feature-card h3 {
//   font-size: 1.2rem;
// }
// 
// .feature-card p,
// .stat-box span {
//   color: var(--muted);
//   font-size: 0.94rem;
// }
// 
// /* Classes */
// .class-grid {
//   grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
// }
// 
// .class-card {
//   background: var(--panel);
//   border: 1px solid var(--border);
//   border-radius: var(--radius);
//   overflow: hidden;
//   transition: transform 0.22s ease, box-shadow 0.22s ease, border-color 0.22s ease;
// }
// 
// .class-card:hover {
//   transform: translateY(-6px);
//   border-color: var(--purple);
//   box-shadow: 0 22px 50px rgba(167, 102, 216, 0.22);
// }
// 
// .class-image {
//   position: relative;
//   aspect-ratio: 6 / 5;
//   overflow: hidden;
// }
// 
// .class-image img {
//   object-fit: cover;
//   transition: transform 0.4s ease;
// }
// 
// .class-card:hover .class-image img {
//   transform: scale(1.05);
// }
// 
// .class-body {
//   padding: 1.4rem;
// }
// 
// .class-body h3 {
//   font-size: 1.35rem;
//   color: var(--gold-strong);
// }
// 
// .class-body h3 small {
//   display: block;
//   font-size: 0.82rem;
//   color: var(--muted);
//   font-family: inherit;
//   letter-spacing: 0.1em;
// }
// 
// .class-body p {
//   color: var(--muted);
//   font-size: 0.94rem;
// }
// 
// .stat-list {
//   list-style: none;
//   padding: 0;
//   margin: 0;
//   display: flex;
//   flex-wrap: wrap;
//   gap: 0.5rem;
// }
// 
// .stat-list li {
//   background: rgba(167, 102, 216, 0.14);
//   border: 1px solid rgba(167, 102, 216, 0.3);
//   border-radius: 999px;
//   padding: 0.25rem 0.7rem;
//   font-size: 0.78rem;
//   color: #d8c4ee;
// }
// 
// .stat-box {
//   padding: 1.8rem;
// }
// 
// .stat-box strong {
//   display: block;
//   color: var(--gold-strong);
//   font-size: 1.25rem;
//   margin-bottom: 0.5rem;
//   font-family: Georgia, serif;
// }
// 
// /* Steps */
// .steps {
//   list-style: none;
//   padding: 0;
//   margin: 0 auto 2.5rem;
//   max-width: 800px;
//   display: grid;
//   gap: 1rem;
// }
// 
// .steps li {
//   display: flex;
//   gap: 1.2rem;
//   align-items: flex-start;
//   padding: 1.2rem 1.5rem;
//   background: var(--panel);
//   border: 1px solid var(--border);
//   border-radius: 12px;
// }
// 
// .steps li > span {
//   flex: 0 0 44px;
//   height: 44px;
//   display: grid;
//   place-items: center;
//   border-radius: 50%;
//   background: linear-gradient(135deg, var(--gold-strong), #c98a3c);
//   color: #241304;
//   font-weight: 900;
// }
// 
// .steps h3 {
//   font-size: 1.1rem;
//   margin-bottom: 0.25rem;
// }
// 
// .steps p {
//   color: var(--muted);
//   margin: 0;
//   font-size: 0.92rem;
// }
// 
// .center-action {
//   text-align: center;
// }
// 
// /* Auth */
// .auth-page {
//   padding-top: 3.5rem;
// }
// 
// .auth-grid {
//   display: grid;
//   grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
//   gap: 1.6rem;
//   max-width: 960px;
//   margin: 0 auto;
// }
// 
// .auth-card {
//   padding: 2rem;
// }
// 
// .auth-card-head {
//   text-align: center;
//   margin-bottom: 1.6rem;
// }
// 
// .auth-icon {
//   font-size: 2.2rem;
// }
// 
// .auth-card-head h2 {
//   margin: 0.4rem 0 0.25rem;
// }
// 
// .auth-card-head p {
//   color: var(--muted);
//   font-size: 0.92rem;
//   margin: 0;
// }
// 
// .form-stack {
//   display: flex;
//   flex-direction: column;
//   gap: 0.55rem;
// }
// 
// .form-stack label {
//   font-size: 0.84rem;
//   font-weight: 700;
//   color: #d5c8e8;
//   margin-top: 0.5rem;
// }
// 
// .form-stack input,
// .form-stack select {
//   width: 100%;
//   padding: 0.8rem 1rem;
//   background: #0d0818;
//   border: 1px solid var(--border);
//   border-radius: 10px;
//   color: var(--text);
//   font-size: 0.95rem;
//   font-family: inherit;
//   transition: border-color 0.18s ease, box-shadow 0.18s ease;
// }
// 
// .form-stack input:focus,
// .form-stack select:focus {
//   outline: none;
//   border-color: var(--gold);
//   box-shadow: 0 0 0 3px rgba(232, 188, 106, 0.16);
// }
// 
// .form-stack .btn {
//   margin-top: 1rem;
// }
// 
// .form-message {
//   padding: 0.7rem 0.9rem;
//   border-radius: 8px;
//   font-size: 0.88rem;
//   margin: 0.8rem 0 0;
// }
// 
// .form-message.error {
//   background: rgba(224, 106, 122, 0.14);
//   border: 1px solid rgba(224, 106, 122, 0.45);
//   color: #ffb3bd;
// }
// 
// .form-message.success {
//   background: rgba(122, 214, 160, 0.12);
//   border: 1px solid rgba(122, 214, 160, 0.4);
//   color: var(--success);
// }
// 
// /* Account */
// .account-head {
//   display: flex;
//   align-items: flex-start;
//   justify-content: space-between;
//   gap: 1rem;
//   flex-wrap: wrap;
//   margin-bottom: 2rem;
// }
// 
// .account-head h1 {
//   font-size: clamp(1.8rem, 4vw, 2.6rem);
// }
// 
// .account-head p.muted {
//   margin: 0;
// }
// 
// .account-grid {
//   display: grid;
//   grid-template-columns: minmax(280px, 360px) 1fr;
//   gap: 1.6rem;
//   align-items: start;
// }
// 
// .panel {
//   padding: 1.8rem;
// }
// 
// .panel-head {
//   margin-bottom: 1.3rem;
// }
// 
// .panel-head h2 {
//   font-size: 1.3rem;
// }
// 
// .panel-head p {
//   color: var(--muted);
//   font-size: 0.9rem;
//   margin: 0;
// }
// 
// .panel-head-row {
//   display: flex;
//   justify-content: space-between;
//   align-items: flex-start;
//   gap: 1rem;
// }
// 
// .state-box {
//   min-height: 220px;
//   display: flex;
//   flex-direction: column;
//   align-items: center;
//   justify-content: center;
//   gap: 0.6rem;
//   text-align: center;
//   border: 1px dashed var(--border);
//   border-radius: 12px;
//   color: var(--muted);
//   padding: 1.5rem;
// }
// 
// .state-box.error {
//   border-color: rgba(224, 106, 122, 0.5);
//   color: #ffb3bd;
// }
// 
// .state-box .muted {
//   margin: 0;
// }
// 
// .state-icon {
//   font-size: 2.5rem;
// }
// 
// .spinner {
//   width: 28px;
//   height: 28px;
//   border: 3px solid var(--border);
//   border-top-color: var(--gold);
//   border-radius: 50%;
//   animation: spin 0.8s linear infinite;
// }
// 
// @keyframes spin {
//   to {
//     transform: rotate(360deg);
//   }
// }
// 
// .table-wrap {
//   overflow-x: auto;
// }
// 
// .character-table {
//   width: 100%;
//   border-collapse: collapse;
//   font-size: 0.92rem;
// }
// 
// .character-table th,
// .character-table td {
//   padding: 0.85rem 0.7rem;
//   text-align: left;
//   border-bottom: 1px solid var(--border);
//   white-space: nowrap;
// }
// 
// .character-table th {
//   color: var(--gold);
//   font-size: 0.76rem;
//   letter-spacing: 0.12em;
//   text-transform: uppercase;
//   background: rgba(232, 188, 106, 0.05);
// }
// 
// .character-table tbody tr {
//   transition: background 0.18s ease;
// }
// 
// .character-table tbody tr:hover {
//   background: rgba(167, 102, 216, 0.1);
// }
// 
// .char-name-cell {
//   font-weight: 700;
//   color: var(--text);
// }
// 
// .class-badge {
//   display: inline-block;
//   padding: 0.18rem 0.65rem;
//   border-radius: 999px;
//   font-size: 0.78rem;
//   background: rgba(167, 102, 216, 0.18);
//   border: 1px solid rgba(167, 102, 216, 0.4);
//   color: #d8c4ee;
// }
// 
// .class-badge.warrior {
//   background: rgba(224, 106, 122, 0.14);
//   border-color: rgba(224, 106, 122, 0.4);
//   color: #ffb3bd;
// }
// 
// .class-badge.archer {
//   background: rgba(232, 188, 106, 0.14);
//   border-color: rgba(232, 188, 106, 0.4);
//   color: var(--gold-strong);
// }
// 
// /* License page */
// .license-grid {
//   grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
// }
// 
// .license-card {
//   overflow: hidden;
// }
// 
// .license-preview {
//   position: relative;
//   aspect-ratio: 3 / 2;
// }
// 
// .license-preview img {
//   object-fit: cover;
// }
// 
// .license-body {
//   padding: 1.3rem;
// }
// 
// .license-body h2 {
//   font-size: 1.15rem;
// }
// 
// .license-body dl {
//   margin: 0;
//   display: grid;
//   grid-template-columns: 90px 1fr;
//   gap: 0.4rem 0.7rem;
//   font-size: 0.86rem;
// }
// 
// .license-body dt {
//   color: var(--gold);
//   font-weight: 700;
// }
// 
// .license-body dd {
//   margin: 0;
//   color: var(--muted);
// }
// 
// .license-note {
//   margin-top: 2rem;
//   padding: 1.5rem;
//   border-left: 3px solid var(--gold);
//   background: var(--panel);
//   border-radius: 0 12px 12px 0;
// }
// 
// .license-note h2 {
//   font-size: 1.2rem;
// }
// 
// .license-note p {
//   color: var(--muted);
//   margin: 0;
// }
// 
// .license-note a {
//   color: var(--gold-strong);
//   text-decoration: underline;
// }
// 
// /* Footer */
// .site-footer {
//   border-top: 1px solid var(--border);
//   background: #07040e;
//   padding: 1.5rem 0;
//   font-size: 0.86rem;
//   color: var(--muted);
// }
// 
// .footer-inner {
//   display: flex;
//   justify-content: space-between;
//   gap: 1rem;
//   flex-wrap: wrap;
// }
// 
// .footer-inner p {
//   margin: 0;
// }
// 
// .footer-inner a {
//   color: var(--gold);
// }
// 
// @media (max-width: 860px) {
//   .header-inner {
//     flex-wrap: wrap;
//     padding: 0.7rem 0;
//   }
// 
//   .main-nav {
//     order: 3;
//     width: 100%;
//     justify-content: center;
//     gap: 1rem;
//     flex-wrap: wrap;
//   }
// 
//   .account-grid {
//     grid-template-columns: 1fr;
//   }
// 
//   .section {
//     padding: 3.5rem 0;
//   }
// 
//   .hero {
//     min-height: 640px;
//   }
// 
//   .hero-overlay {
//     background: linear-gradient(0deg, var(--bg) 0%, rgba(8, 5, 16, 0.7) 60%, rgba(8, 5, 16, 0.4) 100%);
//   }
// }
// 
