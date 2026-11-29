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
