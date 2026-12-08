SELECT job_id, MAX(copies) AS largest_copies
FROM print_lines
GROUP BY job_id
HAVING MAX(copies) > (
  SELECT AVG(copies) FROM print_lines GROUP BY job_id ORDER BY AVG(copies) DESC LIMIT 1
)
ORDER BY job_id;
