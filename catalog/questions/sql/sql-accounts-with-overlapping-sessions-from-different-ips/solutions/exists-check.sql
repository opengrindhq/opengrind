SELECT DISTINCT a.viewer_id AS flagged_viewer
FROM watch_sessions a
WHERE EXISTS (
  SELECT 1
  FROM watch_sessions b
  WHERE b.viewer_id = a.viewer_id
    AND b.device_ip <> a.device_ip
    AND a.opened_at <= b.closed_at
    AND b.opened_at <= a.closed_at
);
