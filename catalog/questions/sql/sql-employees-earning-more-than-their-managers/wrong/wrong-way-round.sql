SELECT c.full_name
FROM ferry_crew AS c
JOIN ferry_crew AS l ON l.lead_id = c.crew_id
WHERE c.pay > l.pay;
