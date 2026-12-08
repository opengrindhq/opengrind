SELECT rider_id
FROM (
  SELECT p.rider_id AS rider_id
  FROM rider_profiles p
  LEFT JOIN rider_balances b ON b.rider_id = p.rider_id
  WHERE b.balance_pence IS NULL
  UNION ALL
  SELECT b.rider_id AS rider_id
  FROM rider_balances b
  LEFT JOIN rider_profiles p ON p.rider_id = b.rider_id
  WHERE p.rider_id IS NULL
) AS missing
ORDER BY rider_id;
