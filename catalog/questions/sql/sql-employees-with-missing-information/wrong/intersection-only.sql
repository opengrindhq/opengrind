SELECT p.rider_id
FROM rider_profiles p
JOIN rider_balances b ON b.rider_id = p.rider_id
ORDER BY p.rider_id;
