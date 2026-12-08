SELECT c.full_name
FROM ferry_crew AS c
LEFT JOIN ferry_crew AS l ON l.crew_id = c.lead_id
WHERE l.crew_id IS NULL OR c.pay > l.pay;
