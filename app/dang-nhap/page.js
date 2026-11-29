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
