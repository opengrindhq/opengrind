SELECT department,
       MAX(CASE WHEN month_no = 1 THEN revenue END) AS jan,
       MAX(CASE WHEN month_no = 2 THEN revenue END) AS feb,
       MAX(CASE WHEN month_no = 3 THEN revenue END) AS mar,
       MAX(CASE WHEN month_no = 4 THEN revenue END) AS apr,
       MAX(CASE WHEN month_no = 5 THEN revenue END) AS may,
       MAX(CASE WHEN month_no = 6 THEN revenue END) AS jun,
       MAX(CASE WHEN month_no = 7 THEN revenue END) AS jul,
       MAX(CASE WHEN month_no = 8 THEN revenue END) AS aug,
       MAX(CASE WHEN month_no = 9 THEN revenue END) AS sep,
       MAX(CASE WHEN month_no = 10 THEN revenue END) AS oct,
       MAX(CASE WHEN month_no = 11 THEN revenue END) AS nov,
       MAX(CASE WHEN month_no = 12 THEN revenue END) AS dec
FROM garden_takings
GROUP BY department
HAVING COUNT(*) > 1
ORDER BY department;
