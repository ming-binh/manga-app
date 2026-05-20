import { Link, useParams } from "react-router-dom";
import { apiClient } from "../api/client";
import { ErrorState } from "../components/ErrorState";
import { LoadingState } from "../components/LoadingState";
import { useAsyncData } from "../hooks/useAsyncData";

function formatDate(value) {
  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return "Unknown date";
  }

  return date.toLocaleDateString("en-US", {
    month: "short",
    day: "numeric",
    year: "numeric",
  });
}

function formatValue(value) {
  return value && value !== "N/A" ? value : "Updating";
}

function getChapterLabel(chapter) {
  return chapter?.chapterNumber && chapter.chapterNumber !== "-" ? `Chapter ${chapter.chapterNumber}` : "Chapter";
}

function formatLanguage(value) {
  if (!value) {
    return "Unknown";
  }

  return value.toUpperCase();
}

export function MangaDetailPage() {
  const { mangaId } = useParams();
  const { data, error, isLoading } = useAsyncData(
    () => apiClient.getMangaDetail(mangaId),
    [mangaId],
  );

  if (isLoading) {
    return <LoadingState label="Loading manga details..." />;
  }

  if (error || !data) {
    return <ErrorState />;
  }

  const firstChapter = data.chapters.at(-1);
  const latestChapter = data.chapters.at(0);
  const detailStats = [
    ["Status", data.status],
    ["Year", data.year],
    ["Language", data.originalLanguage],
    ["Rating", data.contentRating],
  ].filter(([, value]) => value);

  return (
    <div className="detail-page">
      <section className="detail-showcase">
        <img className="detail-showcase__backdrop" src={data.bannerUrl || data.coverUrl} alt="" />
        <div className="detail-showcase__shade" />
        <div className="detail-showcase__content">
          <img className="detail-showcase__cover" src={data.coverUrl} alt={`${data.title} cover`} />
          <div className="detail-showcase__copy">
            <p className="eyebrow">Manga details</p>
            <h1>{data.title}</h1>
            <div className="detail-pills">
              {data.tags.slice(0, 5).map((tag) => (
                <span key={tag}>{tag}</span>
              ))}
            </div>
            <div className="detail-actions">
              {firstChapter ? (
                <Link className="primary-button" to={`/read/${firstChapter.id}`}>
                  Read first chapter
                </Link>
              ) : null}
              {latestChapter ? (
                <Link className="secondary-button" to={`/read/${latestChapter.id}`}>
                  Read latest
                </Link>
              ) : null}
            </div>
          </div>
        </div>
      </section>

      <div className="detail-layout">
        <main className="detail-main">
          <section className="detail-panel">
            <div className="section-heading">
              <div>
                <p className="eyebrow">Synopsis</p>
                <h2>About this manga</h2>
              </div>
            </div>
            <p className="detail-description">{data.description || "MangaDex did not return a synopsis for this title."}</p>
          </section>

          <section className="detail-panel">
            <div className="section-heading">
              <div>
                <p className="eyebrow">Chapters</p>
                <h2>Start reading</h2>
              </div>
            </div>

            {data.chapters.length ? (
              <div className="chapter-list">
                {data.chapters.map((chapter) => (
                  <Link className="chapter-row" key={chapter.id} to={`/read/${chapter.id}`}>
                    <div>
                      <strong>{getChapterLabel(chapter)}</strong>
                      <p>{chapter.title || "Untitled"}</p>
                    </div>
                    <div>
                      <span className="chapter-language">{formatLanguage(chapter.language)}</span>
                      <span>{chapter.scanlationGroup || "Unknown group"}</span>
                      <small>{formatDate(chapter.publishedAt)}</small>
                    </div>
                  </Link>
                ))}
              </div>
            ) : (
              <p className="detail-empty">No readable chapters are available for this language yet.</p>
            )}
          </section>
        </main>

        <aside className="detail-sidebar">
          <section className="detail-panel">
            <p className="eyebrow">Info</p>
            <dl className="detail-meta">
              {detailStats.map(([label, value]) => (
                <div key={label}>
                  <dt>{label}</dt>
                  <dd>{formatValue(value)}</dd>
                </div>
              ))}
              <div>
                <dt>Author</dt>
                <dd>{data.authors.join(", ") || "Updating"}</dd>
              </div>
              <div>
                <dt>Artist</dt>
                <dd>{data.artists.join(", ") || "Updating"}</dd>
              </div>
            </dl>
          </section>
        </aside>
      </div>

      {data.relatedManga?.length ? (
        <section className="detail-panel detail-related-panel">
          <div className="section-heading">
            <div>
              <p className="eyebrow">Same genre</p>
              <h2>Related manga</h2>
            </div>
          </div>
          <div className="related-rail" aria-label="Related manga from the same genre">
            {data.relatedManga.map((item) => (
              <Link className="related-tile" key={item.id} to={`/manga/${item.id}`}>
                <img src={item.coverUrl} alt={`${item.title} cover`} loading="lazy" />
                <strong>{item.title}</strong>
                <span>{item.tags?.slice(0, 2).join(" / ") || item.status}</span>
              </Link>
            ))}
          </div>
        </section>
      ) : null}
    </div>
  );
}
