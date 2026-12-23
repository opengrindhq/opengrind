SELECT weight_grams
FROM loaf_weights
GROUP BY weight_grams
HAVING COUNT(*) = 1
ORDER BY weight_grams DESC
LIMIT 1;
