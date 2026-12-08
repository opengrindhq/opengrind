SELECT roster_id, singer_name, email
FROM choir_roster
WHERE email IN (
  SELECT email
  FROM choir_roster
  GROUP BY email
  HAVING COUNT(*) = 1
)
ORDER BY roster_id;
