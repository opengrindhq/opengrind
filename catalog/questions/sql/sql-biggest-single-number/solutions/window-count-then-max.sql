SELECT MAX(CASE WHEN n = 1 THEN weight_grams END) AS weight_grams
FROM (
  SELECT weight_grams, COUNT(*) OVER (PARTITION BY weight_grams) AS n
  FROM loaf_weights
);
