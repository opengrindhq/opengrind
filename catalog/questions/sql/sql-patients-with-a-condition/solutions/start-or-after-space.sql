SELECT enrollee_id
FROM enrollees
WHERE substr(diagnosis_codes, 1, 5) = 'DIAB1'
   OR instr(diagnosis_codes, ' DIAB1') > 0
ORDER BY enrollee_id;
