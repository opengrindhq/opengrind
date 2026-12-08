SELECT job_id, MAX(copies) AS largest_copies
FROM print_lines
GROUP BY job_id
HAVING MAX(copies) > AVG(copies)
ORDER BY job_id;
