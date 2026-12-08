SELECT crew_id, member_name,
       CASE WHEN shift_slot IS NULL THEN NULL
            WHEN shift_slot = (SELECT MIN(shift_slot) FROM crew_rota) THEN (SELECT MAX(shift_slot) FROM crew_rota)
            ELSE (SELECT MIN(shift_slot) FROM crew_rota) END AS shift_slot
FROM crew_rota
ORDER BY crew_id;
