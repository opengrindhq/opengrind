SELECT m.member_id,
       m.member_name,
       (SELECT COUNT(DISTINCT o.member_name)
        FROM crew_members o
        WHERE o.crew_code = m.crew_code) AS crew_size
FROM crew_members m;
