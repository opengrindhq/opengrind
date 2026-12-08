SELECT s.session_id
FROM playback_sessions s
LEFT JOIN ad_impressions a
  ON a.viewer_id = s.viewer_id
 AND a.shown_at BETWEEN s.started_at AND s.ended_at
WHERE a.impression_id IS NULL;
