WITH stamped AS (
  SELECT member,
         CAST(strftime('%s', clicked_at) AS INTEGER) AS secs,
         LAG(CAST(strftime('%s', clicked_at) AS INTEGER)) OVER (PARTITION BY member ORDER BY clicked_at, click_id) AS prev_secs
  FROM page_clicks
)
SELECT member,
       SUM(CASE WHEN secs - prev_secs > 1800 THEN 1 ELSE 0 END) AS sessions
FROM stamped
GROUP BY member;
