SELECT c.full_name
FROM ferry_crew AS c
WHERE c.pay > (SELECT l.pay FROM ferry_crew AS l WHERE l.crew_id = c.lead_id);
