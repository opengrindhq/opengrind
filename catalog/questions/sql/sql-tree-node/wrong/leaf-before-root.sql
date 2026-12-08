SELECT s.section_id,
       s.section_name,
       CASE
         WHEN k.kids IS NULL THEN 'Leaf'
         WHEN s.sits_under IS NULL THEN 'Root'
         ELSE 'Inner'
       END AS node_type
FROM sections s
LEFT JOIN (
  SELECT sits_under AS parent_id, COUNT(*) AS kids
  FROM sections
  WHERE sits_under IS NOT NULL
  GROUP BY sits_under
) k ON k.parent_id = s.section_id
ORDER BY s.section_id;
