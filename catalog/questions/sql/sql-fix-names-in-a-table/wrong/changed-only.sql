SELECT roster_id, tidy_name
FROM (
  SELECT roster_id, member_name,
         UPPER(SUBSTR(member_name, 1, 1)) || LOWER(SUBSTR(member_name, 2)) AS tidy_name
  FROM choir_roster
)
WHERE tidy_name <> member_name
ORDER BY roster_id;
