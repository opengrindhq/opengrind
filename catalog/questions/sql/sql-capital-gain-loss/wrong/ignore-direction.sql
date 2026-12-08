SELECT crate_code,
       ROUND(SUM(pounds), 2) AS net_pounds
FROM crate_moves
GROUP BY crate_code
ORDER BY crate_code;
