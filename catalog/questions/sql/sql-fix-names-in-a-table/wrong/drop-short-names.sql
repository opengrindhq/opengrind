SELECT roster_id,
       UPPER(SUBSTR(member_name, 1, 1)) || LOWER(SUBSTR(member_name, 2)) AS tidy_name
FROM choir_roster
WHERE LENGTH(member_name) >= 2
ORDER BY roster_id;
