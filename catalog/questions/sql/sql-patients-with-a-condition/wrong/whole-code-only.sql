SELECT enrollee_id
FROM enrollees
WHERE (' ' || diagnosis_codes || ' ') GLOB '* DIAB1 *'
ORDER BY enrollee_id;
