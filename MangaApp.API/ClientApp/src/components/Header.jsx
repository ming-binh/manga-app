import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";

export function Header() {
  const [keyword, setKeyword] = useState("");
  const [theme, setTheme] = useState(() => localStorage.getItem("theme") || "system");
  const navigate = useNavigate();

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

  function onSubmit(event) {
    event.preventDefault();
    const normalizedKeyword = keyword.trim();
    navigate(normalizedKeyword ? `/search?q=${encodeURIComponent(normalizedKeyword)}` : "/search");
  }

  function toggleTheme() {
    setTheme((currentTheme) => (currentTheme === "dark" ? "light" : "dark"));
  }

  return (
    <header className="site-header">
      <div className="site-header__inner">
        <Link className="brand" to="/">
          <span className="brand__mark">M</span>
          <div>
            <strong>Manga Shelf</strong>
            <small>Readable MangaDex library</small>
          </div>
        </Link>

        <nav className="site-nav">
          <Link to="/">Home</Link>
          <Link to="/search">Library</Link>
          <a href="https://mangadex.org" target="_blank" rel="noreferrer">
            MangaDex
          </a>
        </nav>

        <div className="header-actions">
          <form className="search-form" onSubmit={onSubmit}>
            <input
              value={keyword}
              onChange={(event) => setKeyword(event.target.value)}
              placeholder="Search manga..."
              aria-label="Search manga"
            />
            <button type="submit">Search</button>
          </form>
          <button className="theme-toggle" type="button" onClick={toggleTheme} aria-label="Toggle dark mode">
            {theme === "dark" ? "Light" : "Dark"}
          </button>
        </div>
      </div>
    </header>
  );
}
