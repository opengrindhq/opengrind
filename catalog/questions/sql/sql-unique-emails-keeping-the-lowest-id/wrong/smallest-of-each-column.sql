SELECT MIN(roster_id) AS roster_id, MIN(singer_name) AS singer_name, email
FROM choir_roster
GROUP BY email
ORDER BY roster_id;
