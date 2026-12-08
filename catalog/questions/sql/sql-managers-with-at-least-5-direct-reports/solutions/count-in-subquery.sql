SELECT m.baker_name
FROM bakers m
WHERE (SELECT COUNT(*) FROM bakers r WHERE r.reports_to = m.baker_id) >= 5;
