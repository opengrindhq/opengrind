SELECT member_id,
       CASE WHEN COUNT(*) = 1 THEN MIN(unit)
            ELSE MAX(CASE WHEN home_flag = 'Y' THEN unit END)
       END AS unit
FROM crew_postings
GROUP BY member_id;
