WITH only_profiles AS (
  SELECT p.rider_id
  FROM rider_profiles p
  WHERE NOT EXISTS (SELECT 1 FROM rider_balances b WHERE b.rider_id = p.rider_id)
),
only_balances AS (
  SELECT b.rider_id
  FROM rider_balances b
  WHERE NOT EXISTS (SELECT 1 FROM rider_profiles p WHERE p.rider_id = b.rider_id)
)
SELECT rider_id FROM only_profiles
UNION ALL
SELECT rider_id FROM only_balances
ORDER BY rider_id;
