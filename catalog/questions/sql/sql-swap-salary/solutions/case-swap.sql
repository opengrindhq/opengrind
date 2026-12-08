SELECT crew_id,
       member_name,
       CASE WHEN shift_slot = 'early' THEN 'late'
            WHEN shift_slot = 'late' THEN 'early'
            ELSE shift_slot END AS shift_slot
FROM crew_rota
ORDER BY crew_id;
