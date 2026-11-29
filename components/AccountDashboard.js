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
