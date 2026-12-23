SELECT member_id,
       member_name,
       COUNT(*) OVER (PARTITION BY crew_code ORDER BY member_id) AS crew_size
FROM crew_members;
