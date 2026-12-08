SELECT lower(mail_address) AS address
FROM choir_members
GROUP BY lower(mail_address)
HAVING COUNT(*) > 1;
