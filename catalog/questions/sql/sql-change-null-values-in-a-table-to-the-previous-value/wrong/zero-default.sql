SELECT check_no,
       COALESCE(oil_level, LAG(oil_level) OVER (ORDER BY check_no), 0) AS filled_level
FROM lamp_checks
ORDER BY check_no;
