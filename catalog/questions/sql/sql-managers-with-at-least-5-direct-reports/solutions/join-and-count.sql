SELECT m.baker_name
FROM bakers m
JOIN bakers r ON r.reports_to = m.baker_id
GROUP BY m.baker_id, m.baker_name
HAVING COUNT(*) >= 5;
