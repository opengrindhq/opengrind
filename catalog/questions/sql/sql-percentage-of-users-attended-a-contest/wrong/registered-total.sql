SELECT contest_id,
       ROUND(100.0 * COUNT(DISTINCT baker_id) / (SELECT COUNT(DISTINCT baker_id) FROM contest_entries), 2) AS percentage
FROM contest_entries
GROUP BY contest_id
ORDER BY percentage DESC, contest_id ASC;
