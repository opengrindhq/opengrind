SELECT MAX(weight_grams) AS weight_grams
FROM (
  SELECT weight_grams
  FROM loaf_weights
  GROUP BY weight_grams
  HAVING COUNT(*) <= 2
);
