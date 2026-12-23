SELECT member_id, unit
FROM crew_postings
WHERE home_flag = 'Y'
UNION ALL
SELECT member_id, unit
FROM crew_postings
WHERE member_id IN (SELECT member_id FROM crew_postings GROUP BY member_id HAVING COUNT(*) = 1);
