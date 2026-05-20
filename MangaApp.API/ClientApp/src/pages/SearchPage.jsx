import { useSearchParams } from "react-router-dom";
import { apiClient } from "../api/client";
import { ErrorState } from "../components/ErrorState";
import { LoadingState } from "../components/LoadingState";
import { MangaSection } from "../components/MangaSection";
import { useAsyncData } from "../hooks/useAsyncData";

export function SearchPage() {
  const [searchParams] = useSearchParams();
  const keyword = searchParams.get("q") ?? "";

  const { data, error, isLoading } = useAsyncData(
    () => apiClient.searchManga({ keyword, pageSize: 20 }),
    [keyword],
  );

  if (isLoading) {
    return <LoadingState label="Searching manga..." />;
  }

  if (error || !data) {
    return <ErrorState />;
  }

  return (
    <div className="page-stack">
      <section className="search-hero">
        <p className="eyebrow">Search</p>
        <h1>{keyword ? `Results for "${keyword}"` : "MangaDex library"}</h1>
        <p>Data is fetched directly from MangaDex through the ASP.NET Core API.</p>
      </section>
      <MangaSection title="Manga list" eyebrow="Results" items={data} />
    </div>
  );
}
