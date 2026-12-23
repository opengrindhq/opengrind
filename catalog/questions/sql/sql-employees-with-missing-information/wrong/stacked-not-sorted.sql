SELECT p.rider_id
FROM rider_profiles p
WHERE NOT EXISTS (SELECT 1 FROM rider_balances b WHERE b.rider_id = p.rider_id)
UNION ALL
SELECT b.rider_id
FROM rider_balances b
WHERE NOT EXISTS (SELECT 1 FROM rider_profiles p WHERE p.rider_id = b.rider_id);
