SELECT department,
       SUM(CASE WHEN month_no = 1 THEN revenue END) AS jan,
       SUM(CASE WHEN month_no = 2 THEN revenue END) AS feb,
       SUM(CASE WHEN month_no = 3 THEN revenue END) AS mar,
       SUM(CASE WHEN month_no = 4 THEN revenue END) AS apr,
       SUM(CASE WHEN month_no = 5 THEN revenue END) AS may,
       SUM(CASE WHEN month_no = 6 THEN revenue END) AS jun,
       SUM(CASE WHEN month_no = 7 THEN revenue END) AS jul,
       SUM(CASE WHEN month_no = 8 THEN revenue END) AS aug,
       SUM(CASE WHEN month_no = 9 THEN revenue END) AS sep,
       SUM(CASE WHEN month_no = 10 THEN revenue END) AS oct,
       SUM(CASE WHEN month_no = 11 THEN revenue END) AS nov,
       SUM(CASE WHEN month_no = 12 THEN revenue END) AS dec
FROM garden_takings
GROUP BY department
ORDER BY department;
