SELECT crate_code,
       ROUND(SUM(CASE WHEN move_kind = 'sold' THEN pounds END) - SUM(CASE WHEN move_kind = 'bought' THEN pounds END), 2) AS net_pounds
FROM crate_moves
GROUP BY crate_code
ORDER BY crate_code;
