SELECT member_id,
       member_name,
       COUNT(*) OVER (PARTITION BY crew_code) AS crew_size
FROM crew_members;
