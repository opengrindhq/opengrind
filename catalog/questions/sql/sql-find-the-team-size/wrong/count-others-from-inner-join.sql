SELECT m.member_id,
       m.member_name,
       COUNT(o.member_id) + 1 AS crew_size
FROM crew_members m
JOIN crew_members o
  ON o.crew_code = m.crew_code
 AND o.member_id <> m.member_id
GROUP BY m.member_id, m.member_name;
