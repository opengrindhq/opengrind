SELECT department,
       SUM(CASE WHEN month_no = 1 THEN revenue ELSE 0 END) AS jan,
       SUM(CASE WHEN month_no = 2 THEN revenue ELSE 0 END) AS feb,
       SUM(CASE WHEN month_no = 3 THEN revenue ELSE 0 END) AS mar,
       SUM(CASE WHEN month_no = 4 THEN revenue ELSE 0 END) AS apr,
       SUM(CASE WHEN month_no = 5 THEN revenue ELSE 0 END) AS may,
       SUM(CASE WHEN month_no = 6 THEN revenue ELSE 0 END) AS jun,
       SUM(CASE WHEN month_no = 7 THEN revenue ELSE 0 END) AS jul,
       SUM(CASE WHEN month_no = 8 THEN revenue ELSE 0 END) AS aug,
       SUM(CASE WHEN month_no = 9 THEN revenue ELSE 0 END) AS sep,
       SUM(CASE WHEN month_no = 10 THEN revenue ELSE 0 END) AS oct,
       SUM(CASE WHEN month_no = 11 THEN revenue ELSE 0 END) AS nov,
       SUM(CASE WHEN month_no = 12 THEN revenue ELSE 0 END) AS dec
FROM garden_takings
GROUP BY department
ORDER BY department;
