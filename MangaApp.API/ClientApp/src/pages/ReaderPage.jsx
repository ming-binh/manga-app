import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { apiClient } from "../api/client";
import { ErrorState } from "../components/ErrorState";
import { LoadingState } from "../components/LoadingState";
import { useAsyncData } from "../hooks/useAsyncData";

export function ReaderPage() {
  const { chapterId } = useParams();
  const [mode, setMode] = useState("scroll");
  const [currentPage, setCurrentPage] = useState(0);
  const [theme, setTheme] = useState(() => localStorage.getItem("theme") || "system");
  const { data, error, isLoading } = useAsyncData(
    () => apiClient.getChapter(chapterId),
    [chapterId],
  );

  useEffect(() => {
    const root = document.documentElement;
    if (theme === "system") {
      root.removeAttribute("data-theme");
      localStorage.removeItem("theme");
      return;
    }

    root.dataset.theme = theme;
    localStorage.setItem("theme", theme);
  }, [theme]);

  useEffect(() => {
    setCurrentPage(0);
  }, [chapterId, mode]);

  if (isLoading) {
    return <LoadingState label="Loading chapter..." />;
  }

  if (error || !data) {
    return <ErrorState />;
  }

  const activePages = mode === "paged" ? [data.pageUrls[currentPage]] : data.pageUrls;
  const chapterTitle = data.chapterTitle ? ` - ${data.chapterTitle}` : "";

  return (
    <div className="reader-page">
      <div className="reader-toolbar">
        <Link className="reader-back" to={`/manga/${data.mangaId}`}>Back to manga</Link>
        <div className="reader-heading">
          <strong>{data.mangaTitle}</strong>
          <p>
            Chapter {data.chapterNumber}{chapterTitle}
          </p>
        </div>
        <div className="reader-actions">
          <button type="button" onClick={() => setMode((current) => (current === "scroll" ? "paged" : "scroll"))}>
            {mode === "scroll" ? "Paged mode" : "Scroll mode"}
          </button>
          <button
            type="button"
            onClick={() => setTheme((currentTheme) => (currentTheme === "dark" ? "light" : "dark"))}
          >
            {theme === "dark" ? "Light" : "Dark"}
          </button>
        </div>
      </div>

      {mode === "paged" ? (
        <div className="reader-pager">
          <button type="button" disabled={currentPage === 0} onClick={() => setCurrentPage((page) => Math.max(page - 1, 0))}>
            Previous page
          </button>
          <span>
            {currentPage + 1} / {data.pageUrls.length}
          </span>
          <button
            type="button"
            disabled={currentPage >= data.pageUrls.length - 1}
            onClick={() => setCurrentPage((page) => Math.min(page + 1, data.pageUrls.length - 1))}
          >
            Next page
          </button>
        </div>
      ) : null}

      <div className={mode === "scroll" ? "reader-strip" : "reader-strip reader-strip--paged"}>
        {activePages.map((pageUrl, index) => (
          <img key={pageUrl} src={pageUrl} alt={`Page ${mode === "paged" ? currentPage + 1 : index + 1}`} loading="lazy" />
        ))}
      </div>
    </div>
  );
}
