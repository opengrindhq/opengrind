SELECT s.section_id,
       s.section_name,
       CASE
         WHEN s.sits_under IS NULL THEN 'Root'
         WHEN c.section_id IS NULL THEN 'Leaf'
         ELSE 'Inner'
       END AS node_type
FROM sections s
LEFT JOIN sections c ON c.sits_under = s.section_id
ORDER BY s.section_id;
