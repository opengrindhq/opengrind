SELECT c.check_no AS check_no,
       COALESCE(c.oil_level, (SELECT p.oil_level
                              FROM lamp_checks p
                              WHERE p.check_no < c.check_no AND p.oil_level IS NOT NULL
                              ORDER BY p.check_no DESC
                              LIMIT 1)) AS filled_level
FROM lamp_checks c
ORDER BY c.check_no;
