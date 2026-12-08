WITH base AS (
  SELECT member, click_id, clicked_at,
         CAST(substr(clicked_at, 12, 2) AS INTEGER) * 3600
         + CAST(substr(clicked_at, 15, 2) AS INTEGER) * 60
         + CAST(substr(clicked_at, 18, 2) AS INTEGER) AS tod
  FROM page_clicks
),
ordered AS (
  SELECT member, tod,
         LAG(tod) OVER (PARTITION BY member ORDER BY clicked_at, click_id) AS prev_tod
  FROM base
),
flagged AS (
  SELECT member,
         CASE WHEN prev_tod IS NULL OR tod - prev_tod > 1800 THEN 1 ELSE 0 END AS starts_session
  FROM ordered
)
SELECT member, SUM(starts_session) AS sessions
FROM flagged
GROUP BY member;
