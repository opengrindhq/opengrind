WITH sizes AS (
  SELECT category, SUM(unit_area) AS batch_area, COUNT(*) AS kinds
  FROM item_types
  GROUP BY category
),
prime_type AS (
  SELECT batch_area, kinds FROM sizes WHERE category = 'prime'
),
non_prime_type AS (
  SELECT batch_area, kinds FROM sizes WHERE category = 'non-prime'
),
prime_batches AS (
  SELECT (SELECT total_area FROM warehouse) / batch_area AS batches
  FROM prime_type
),
non_prime_batches AS (
  SELECT ((SELECT total_area FROM warehouse) - (SELECT batches FROM prime_batches) * (SELECT batch_area FROM prime_type)) / batch_area AS batches
  FROM non_prime_type
),
stocked AS (
  SELECT 0 AS sort_key, 'prime' AS category,
         (SELECT batches FROM prime_batches) * (SELECT kinds FROM prime_type) AS items_stocked
  UNION ALL
  SELECT 1, 'non-prime',
         (SELECT batches FROM non_prime_batches) * (SELECT kinds FROM non_prime_type)
  FROM non_prime_batches
  WHERE batches > 0
)
SELECT category, items_stocked
FROM stocked
ORDER BY sort_key;
