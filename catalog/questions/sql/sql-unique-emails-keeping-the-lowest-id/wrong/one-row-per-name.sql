WITH ranked AS (
  SELECT roster_id, singer_name, email,
         ROW_NUMBER() OVER (PARTITION BY singer_name ORDER BY roster_id) AS place
  FROM choir_roster
)
SELECT roster_id, singer_name, email
FROM ranked
WHERE place = 1
ORDER BY roster_id;
