SELECT r.roster_id, r.singer_name, r.email
FROM choir_roster r
WHERE NOT EXISTS (
  SELECT 1
  FROM choir_roster o
  WHERE o.email = r.email AND o.roster_id < r.roster_id
)
ORDER BY r.roster_id;
