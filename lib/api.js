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
