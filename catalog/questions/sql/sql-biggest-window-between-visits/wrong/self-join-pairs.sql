WITH days AS (
  SELECT DISTINCT member_id, visited_on
  FROM studio_sessions
  WHERE visited_on <= '2026-06-30'
)
SELECT a.member_id AS member_id,
       CAST(MAX(julianday(b.visited_on) - julianday(a.visited_on)) AS INTEGER) AS longest_gap_days
FROM days a
JOIN days b ON b.member_id = a.member_id AND b.visited_on > a.visited_on
WHERE NOT EXISTS (
  SELECT 1 FROM days c
  WHERE c.member_id = a.member_id AND c.visited_on > a.visited_on AND c.visited_on < b.visited_on
)
GROUP BY a.member_id
ORDER BY a.member_id;
