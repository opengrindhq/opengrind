SELECT s.session_id
FROM playback_sessions s
WHERE NOT EXISTS (
  SELECT 1
  FROM ad_impressions a
  WHERE a.viewer_id = s.viewer_id
    AND a.shown_at BETWEEN s.started_at AND s.ended_at
);
