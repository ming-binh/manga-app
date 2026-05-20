import { Link } from "react-router-dom";

export function Footer() {
  return (
    <footer className="site-footer">
      <div className="site-footer__inner">
        <div className="site-footer__brand">
          <span className="brand__mark">M</span>
          <div>
            <strong>Manga Shelf</strong>
            <p>Browse fresh updates, discover popular series, and read through a clean MangaDex-powered library.</p>
          </div>
        </div>

        <nav className="site-footer__links" aria-label="Footer navigation">
          <Link to="/">Home</Link>
          <Link to="/search">Library</Link>
          <a href="https://mangadex.org" target="_blank" rel="noreferrer">
            MangaDex
          </a>
        </nav>
      </div>
    </footer>
  );
}
