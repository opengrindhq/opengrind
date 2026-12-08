SELECT member_id, MAX(unit) AS unit
FROM crew_postings
GROUP BY member_id;
