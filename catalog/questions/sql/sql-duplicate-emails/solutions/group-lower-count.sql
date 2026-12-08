SELECT lower(mail_address) AS address
FROM choir_members
WHERE mail_address IS NOT NULL
GROUP BY lower(mail_address)
HAVING COUNT(*) > 1;
