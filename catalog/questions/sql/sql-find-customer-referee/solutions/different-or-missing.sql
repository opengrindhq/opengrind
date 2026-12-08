SELECT nickname
FROM shoppers
WHERE referred_by <> 3 OR referred_by IS NULL;
