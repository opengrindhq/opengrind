WITH step1 AS (
  SELECT crew_id, member_name,
         CASE WHEN shift_slot = 'early' THEN 'late' ELSE shift_slot END AS shift_slot
  FROM crew_rota
),
step2 AS (
  SELECT crew_id, member_name,
         CASE WHEN shift_slot = 'late' THEN 'early' ELSE shift_slot END AS shift_slot
  FROM step1
)
SELECT crew_id, member_name, shift_slot
FROM step2
ORDER BY crew_id;
