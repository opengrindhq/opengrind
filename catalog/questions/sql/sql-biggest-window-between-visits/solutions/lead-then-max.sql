WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
),
steps AS (
  SELECT member_id,
         julianday(visited_on) AS day,
         LEAD(julianday(visited_on)) OVER (PARTITION BY member_id ORDER BY visited_on) AS next_day
  FROM days
),
gaps AS (
  SELECT member_id, COALESCE(next_day, julianday('2026-06-30')) - day AS gap
  FROM steps
)
SELECT member_id, CAST(MAX(gap) AS INTEGER) AS longest_gap_days
FROM gaps
GROUP BY member_id
ORDER BY member_id;
