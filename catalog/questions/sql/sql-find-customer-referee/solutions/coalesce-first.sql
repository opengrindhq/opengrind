SELECT nickname
FROM shoppers
WHERE COALESCE(referred_by, 0) <> 3;
