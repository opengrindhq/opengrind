WITH stamped AS (
  SELECT member,
         CAST(strftime('%s', clicked_at) AS INTEGER) AS secs,
         LAG(CAST(strftime('%s', clicked_at) AS INTEGER)) OVER (PARTITION BY member ORDER BY clicked_at, click_id) AS prev_secs
  FROM page_clicks
),
flagged AS (
  SELECT member,
         CASE WHEN prev_secs IS NULL OR (secs - prev_secs) / 60 > 30 THEN 1 ELSE 0 END AS starts_session
  FROM stamped
)
SELECT member, SUM(starts_session) AS sessions
FROM flagged
GROUP BY member;
