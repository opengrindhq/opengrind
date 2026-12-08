SELECT c.crate_code AS crate_code,
       ROUND(COALESCE((SELECT SUM(s.pounds) FROM crate_moves s
                       WHERE s.crate_code = c.crate_code AND s.move_kind = 'sold'), 0)
           - COALESCE((SELECT SUM(b.pounds) FROM crate_moves b
                       WHERE b.crate_code = c.crate_code AND b.move_kind = 'bought'), 0), 2) AS net_pounds
FROM (SELECT DISTINCT crate_code FROM crate_moves) c
ORDER BY c.crate_code;
