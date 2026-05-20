import { Link } from "react-router-dom";

function formatRelativeTime(value) {
  if (!value) {
    return "recently";
  }

  const then = new Date(value).getTime();

  if (Number.isNaN(then)) {
    return "recently";
  }

  const seconds = Math.max(0, Math.floor((Date.now() - then) / 1000));
  const units = [
    ["year", 31536000],
    ["month", 2592000],
    ["week", 604800],
    ["day", 86400],
    ["hour", 3600],
    ["minute", 60],
  ];

  for (const [unit, unitSeconds] of units) {
    const amount = Math.floor(seconds / unitSeconds);

    if (amount >= 1) {
      return `${amount} ${unit}${amount > 1 ? "s" : ""} ago`;
    }
  }

  return "just now";
}

function formatChapterLabel(chapter) {
  if (!chapter || chapter === "..." || chapter === "-") {
    return "Latest update";
  }

  return `Chapter ${chapter}`;
}

function LatestUpdatesRail({ items }) {
  return (
    <>
      <div className="latest-rail" aria-label="Latest manga updates">
        {items.slice(0, 24).map((item) => (
          <Link className="latest-card" key={item.id} to={`/manga/${item.id}`}>
            <img className="latest-card__cover" src={item.coverUrl} alt={`${item.title} cover`} loading="lazy" />
            <strong>{item.title}</strong>
            <span>
              {formatChapterLabel(item.latestChapter)} - {formatRelativeTime(item.latestUpdatedAt)}
            </span>
          </Link>
        ))}
      </div>

      <div className="section-footer">
        <Link to="/search">View all latest manga</Link>
      </div>
    </>
  );
}

export function MangaSection({ title, eyebrow, items, ranked = false, variant = "grid" }) {
  return (
    <section className={variant === "latest" ? "panel-section panel-section--latest" : "panel-section"}>
      <div className="section-heading">
        <div>
          <p className="eyebrow">{eyebrow}</p>
          <h2>{title}</h2>
        </div>
      </div>

      {variant === "latest" ? <LatestUpdatesRail items={items} /> : null}

      {variant !== "latest" ? (
        <div className={ranked ? "manga-grid manga-grid--ranked" : "manga-grid"}>
          {items.map((item, index) => (
            <Link className="manga-card" key={item.id} to={`/manga/${item.id}`}>
              <div className="manga-card__image">
                <img src={item.coverUrl} alt={item.title} loading="lazy" />
                {ranked ? <span className="rank-badge">{String(index + 1).padStart(2, "0")}</span> : null}
              </div>
              <div className="manga-card__body">
                <h3>{item.title}</h3>
                <p>{item.description || "Synopsis will be added when MangaDex provides it."}</p>
                <div className="manga-card__tags">
                  {(item.tags || []).slice(0, 3).map((tag) => (
                    <span key={tag}>{tag}</span>
                  ))}
                </div>
                <div className="manga-card__footer">
                  <span>{item.status}</span>
                  <strong>{formatChapterLabel(item.latestChapter)}</strong>
                </div>
              </div>
            </Link>
          ))}
        </div>
      ) : null}
    </section>
  );
}
