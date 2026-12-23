WITH steps AS (
  SELECT member_id,
         visited_on,
         LEAD(visited_on) OVER (PARTITION BY member_id ORDER BY visited_on) AS next_day
  FROM studio_sessions
)
SELECT member_id,
       CAST(MAX(julianday(COALESCE(next_day, '2026-06-30')) - julianday(visited_on)) AS INTEGER) AS longest_gap_days
FROM steps
WHERE visited_on <= '2026-06-30'
GROUP BY member_id
ORDER BY member_id;
