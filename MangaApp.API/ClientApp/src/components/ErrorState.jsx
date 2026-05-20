export function ErrorState({ message = "Could not load data from MangaDex." }) {
  return (
    <div className="status-card status-card--error">
      <strong>Something went wrong</strong>
      <p>{message}</p>
    </div>
  );
}
