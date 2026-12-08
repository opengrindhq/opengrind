SELECT mail_address AS address
FROM choir_members
GROUP BY mail_address
HAVING COUNT(*) > 1;
