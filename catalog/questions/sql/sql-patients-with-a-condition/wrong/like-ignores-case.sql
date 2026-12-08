SELECT enrollee_id
FROM enrollees
WHERE (' ' || diagnosis_codes) LIKE '% DIAB1%'
ORDER BY enrollee_id;
