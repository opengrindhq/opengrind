SELECT roster_id, singer_name, email
FROM choir_roster r
WHERE r.rowid = (
  SELECT MIN(o.rowid)
  FROM choir_roster o
  WHERE o.email = r.email
)
ORDER BY roster_id;
