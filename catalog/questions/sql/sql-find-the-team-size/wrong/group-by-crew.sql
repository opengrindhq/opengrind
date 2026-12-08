SELECT member_id,
       member_name,
       COUNT(*) AS crew_size
FROM crew_members
GROUP BY crew_code;
