SELECT c.full_name
FROM ferry_crew AS c
LEFT JOIN ferry_crew AS l ON l.crew_id = c.lead_id
WHERE c.pay > COALESCE(l.pay, 0);
