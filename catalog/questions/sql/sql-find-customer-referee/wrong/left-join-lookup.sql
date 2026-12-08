SELECT s.nickname
FROM shoppers s
LEFT JOIN shoppers r ON r.shopper_id = s.referred_by
WHERE r.shopper_id IS NULL OR r.shopper_id <> 3;
