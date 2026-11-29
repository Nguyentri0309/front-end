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
