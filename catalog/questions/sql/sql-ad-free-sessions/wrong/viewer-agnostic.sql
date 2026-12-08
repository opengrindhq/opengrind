SELECT s.session_id
FROM playback_sessions s
WHERE NOT EXISTS (
  SELECT 1
  FROM ad_impressions a
  WHERE a.shown_at BETWEEN s.started_at AND s.ended_at
);
