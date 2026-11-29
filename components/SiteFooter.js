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
