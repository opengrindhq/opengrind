SELECT COALESCE(MAX(weight_grams), 0) AS weight_grams
FROM (
  SELECT weight_grams
  FROM loaf_weights
  GROUP BY weight_grams
  HAVING COUNT(*) = 1
);
