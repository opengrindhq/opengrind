SELECT s.section_id,
       s.section_name,
       CASE
         WHEN s.sits_under IS NULL THEN 'Root'
         WHEN s.section_id NOT IN (SELECT sits_under FROM sections) THEN 'Leaf'
         ELSE 'Inner'
       END AS node_type
FROM sections s
ORDER BY s.section_id;
