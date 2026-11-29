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
