import { useState } from "react";
import { apiClient } from "../api/client";
import { ErrorState } from "../components/ErrorState";
import { HeroCarousel } from "../components/HeroCarousel";
import { LoadingState } from "../components/LoadingState";
import { MangaSection } from "../components/MangaSection";
import { useAsyncData } from "../hooks/useAsyncData";

const initialFilters = {
  keyword: "",
  genreId: "",
  sort: "hot",
  status: "",
  contentRating: "",
  originalLanguage: "",
  year: "",
  language: "en",
};

const sortOptions = [
  ["hot", "Hot"],
  ["latest_update", "Latest update"],
  ["most_viewed", "Most view"],
  ["best_rating", "Best rating"],
  ["newest", "Newest"],
  ["oldest", "Oldest"],
  ["title_az", "Title A-Z"],
];

const statusOptions = [
  ["", "Any status"],
  ["ongoing", "Ongoing"],
  ["completed", "Completed"],
  ["hiatus", "Hiatus"],
  ["cancelled", "Cancelled"],
];

const ratingOptions = [
  ["", "Safe + Suggestive"],
  ["safe", "Safe"],
  ["suggestive", "Suggestive"],
  ["erotica", "Mature"],
];

const languageOptions = [
  ["en", "English"],
  ["ja", "Japanese"],
  ["ko", "Korean"],
  ["zh", "Chinese"],
  ["vi", "Vietnamese"],
];

export function HomePage() {
  const [filters, setFilters] = useState(initialFilters);
  const [submittedFilters, setSubmittedFilters] = useState(null);
  const { data, error, isLoading } = useAsyncData(() => apiClient.getHome(), []);
  const {
    data: filteredManga,
    error: filterError,
    isLoading: isFiltering,
  } = useAsyncData(
    () =>
      submittedFilters
        ? apiClient.searchManga({
            ...submittedFilters,
            pageSize: 12,
            year: submittedFilters.year ? Number(submittedFilters.year) : undefined,
          })
        : Promise.resolve(null),
    [submittedFilters],
  );

  function updateFilter(name, value) {
    setFilters((current) => ({
      ...current,
      [name]: value,
    }));
  }

  function onSubmit(event) {
    event.preventDefault();
    setSubmittedFilters(filters);
  }

  function onReset() {
    setFilters(initialFilters);
    setSubmittedFilters(null);
  }

  if (isLoading) {
    return <LoadingState label="Loading home page..." />;
  }

  if (error || !data) {
    return <ErrorState />;
  }

  return (
    <div className="page-stack">
      <HeroCarousel items={data.heroManga} />

      <section className="filter-panel" aria-labelledby="home-filter-title">
        <div className="filter-panel__heading">
          <div>
            <p className="eyebrow">Advanced search</p>
            <h2 id="home-filter-title">Find manga by filters</h2>
          </div>
          <button className="secondary-button" type="button" onClick={onReset}>
            Reset
          </button>
        </div>

        <form className="filter-form" onSubmit={onSubmit}>
          <label className="filter-field filter-field--wide">
            <span>Keyword</span>
            <input
              value={filters.keyword}
              onChange={(event) => updateFilter("keyword", event.target.value)}
              placeholder="Title, author, theme..."
            />
          </label>

          <label className="filter-field">
            <span>Genres</span>
            <select value={filters.genreId} onChange={(event) => updateFilter("genreId", event.target.value)}>
              <option value="">All genres</option>
              {data.genres.map((genre) => (
                <option key={genre.id} value={genre.id}>
                  {genre.name}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Sort by</span>
            <select value={filters.sort} onChange={(event) => updateFilter("sort", event.target.value)}>
              {sortOptions.map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Status</span>
            <select value={filters.status} onChange={(event) => updateFilter("status", event.target.value)}>
              {statusOptions.map(([value, label]) => (
                <option key={value || "any"} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Content</span>
            <select
              value={filters.contentRating}
              onChange={(event) => updateFilter("contentRating", event.target.value)}
            >
              {ratingOptions.map(([value, label]) => (
                <option key={value || "default"} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Translated</span>
            <select value={filters.language} onChange={(event) => updateFilter("language", event.target.value)}>
              {languageOptions.map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Original</span>
            <select
              value={filters.originalLanguage}
              onChange={(event) => updateFilter("originalLanguage", event.target.value)}
            >
              <option value="">Any language</option>
              {languageOptions.map(([value, label]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>

          <label className="filter-field">
            <span>Year</span>
            <input
              type="number"
              min="1950"
              max="2035"
              value={filters.year}
              onChange={(event) => updateFilter("year", event.target.value)}
              placeholder="Any year"
            />
          </label>

          <button className="primary-button filter-submit" type="submit">
            Search by filters
          </button>
        </form>
      </section>

      {isFiltering ? <LoadingState label="Filtering manga..." /> : null}
      {filterError ? <ErrorState /> : null}
      {filteredManga ? (
        <MangaSection title="Filtered results" eyebrow={`${filteredManga.length} matches`} items={filteredManga} />
      ) : null}

      <MangaSection title="Latest updates" eyebrow="Fresh chapters" items={data.latestManga} variant="latest" />
      <MangaSection title="Featured manga" eyebrow="Most followed" items={data.featuredManga} ranked />
    </div>
  );
}
