export function LoadingState({ label = "Loading data..." }) {
  return (
    <div className="status-card">
      <div className="loader" />
      <p>{label}</p>
    </div>
  );
}
