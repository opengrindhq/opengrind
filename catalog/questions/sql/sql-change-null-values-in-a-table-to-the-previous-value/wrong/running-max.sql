SELECT c.check_no AS check_no,
       COALESCE(c.oil_level, (SELECT MAX(p.oil_level)
                              FROM lamp_checks p
                              WHERE p.check_no < c.check_no)) AS filled_level
FROM lamp_checks c
ORDER BY c.check_no;
