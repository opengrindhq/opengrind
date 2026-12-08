WITH RECURSIVE chain(root, id) AS (
  SELECT reports_to, baker_id FROM bakers WHERE reports_to IS NOT NULL
  UNION ALL
  SELECT c.root, b.baker_id
  FROM chain c
  JOIN bakers b ON b.reports_to = c.id
)
SELECT m.baker_name
FROM bakers m
JOIN chain c ON c.root = m.baker_id
GROUP BY m.baker_id, m.baker_name
HAVING COUNT(*) >= 5;
