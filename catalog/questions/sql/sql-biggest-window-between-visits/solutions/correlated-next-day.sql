WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
)
SELECT d.member_id AS member_id,
       CAST(MAX(julianday(COALESCE((SELECT MIN(e.visited_on) FROM days e WHERE e.member_id = d.member_id AND e.visited_on > d.visited_on), '2026-06-30')) - julianday(d.visited_on)) AS INTEGER) AS longest_gap_days
FROM days d
GROUP BY d.member_id
ORDER BY d.member_id;
