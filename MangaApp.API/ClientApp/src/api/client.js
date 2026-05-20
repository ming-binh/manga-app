const headers = {
  Accept: "application/json",
};

async function request(path) {
  const response = await fetch(path, { headers });

  if (!response.ok) {
    throw new Error(`Request failed with status ${response.status}`);
  }

  return response.json();
}

export const apiClient = {
  getHome: () => request("/api/home"),
  searchManga: (params) => {
    const searchParams = new URLSearchParams();

    Object.entries(params).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== "") {
        searchParams.set(key, value);
      }
    });

    return request(`/api/manga?${searchParams.toString()}`);
  },
  getMangaDetail: (mangaId, language = "en") =>
    request(`/api/manga/${mangaId}?language=${encodeURIComponent(language)}`),
  getChapter: (chapterId) => request(`/api/chapters/${chapterId}`),
};
