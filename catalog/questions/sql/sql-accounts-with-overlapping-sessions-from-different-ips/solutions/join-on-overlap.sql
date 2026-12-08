SELECT DISTINCT a.viewer_id AS flagged_viewer
FROM watch_sessions a
JOIN watch_sessions b
  ON b.viewer_id = a.viewer_id
 AND b.device_ip <> a.device_ip
 AND a.opened_at <= b.closed_at
 AND b.opened_at <= a.closed_at;
