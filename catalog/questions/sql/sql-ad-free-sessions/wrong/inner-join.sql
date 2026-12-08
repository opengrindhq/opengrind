SELECT DISTINCT s.session_id
FROM playback_sessions s
JOIN ad_impressions a ON a.viewer_id = s.viewer_id
WHERE a.shown_at NOT BETWEEN s.started_at AND s.ended_at;
