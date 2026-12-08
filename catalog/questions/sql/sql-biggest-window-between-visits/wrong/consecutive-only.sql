WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
),
steps AS (
  SELECT member_id,
         julianday(LEAD(visited_on) OVER (PARTITION BY member_id ORDER BY visited_on)) - julianday(visited_on) AS gap
  FROM days
)
SELECT member_id, CAST(MAX(gap) AS INTEGER) AS longest_gap_days
FROM steps
GROUP BY member_id
ORDER BY member_id;
