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
