SELECT crate_code,
       ROUND(MAX(0, SUM(CASE WHEN move_kind = 'sold' THEN pounds ELSE -pounds END)), 2) AS net_pounds
FROM crate_moves
GROUP BY crate_code
ORDER BY crate_code;
