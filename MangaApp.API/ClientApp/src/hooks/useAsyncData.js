import { useEffect, useState } from "react";

export function useAsyncData(loader, dependencies) {
  const [state, setState] = useState({
    data: null,
    error: null,
    isLoading: true,
  });

  useEffect(() => {
    let cancelled = false;

    setState((current) => ({
      ...current,
      isLoading: true,
      error: null,
    }));

    loader()
      .then((data) => {
        if (!cancelled) {
          setState({ data, error: null, isLoading: false });
        }
      })
      .catch((error) => {
        if (!cancelled) {
          setState({ data: null, error, isLoading: false });
        }
      });

    return () => {
      cancelled = true;
    };
  }, dependencies);

  return state;
}
