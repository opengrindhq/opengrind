SELECT check_no,
       COALESCE(oil_level, LAG(oil_level) OVER (ORDER BY check_no)) AS filled_level
FROM lamp_checks
ORDER BY check_no;
