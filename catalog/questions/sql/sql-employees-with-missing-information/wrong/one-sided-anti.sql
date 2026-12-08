SELECT p.rider_id
FROM rider_profiles p
LEFT JOIN rider_balances b ON b.rider_id = p.rider_id
WHERE b.rider_id IS NULL
ORDER BY p.rider_id;
