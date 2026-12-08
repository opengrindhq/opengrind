SELECT crew_id, member_name, 'late' AS shift_slot
FROM crew_rota
WHERE shift_slot = 'early'
UNION ALL
SELECT crew_id, member_name, 'early' AS shift_slot
FROM crew_rota
WHERE shift_slot = 'late'
UNION ALL
SELECT crew_id, member_name, shift_slot
FROM crew_rota
WHERE shift_slot IS NULL OR shift_slot NOT IN ('early', 'late')
ORDER BY crew_id;
