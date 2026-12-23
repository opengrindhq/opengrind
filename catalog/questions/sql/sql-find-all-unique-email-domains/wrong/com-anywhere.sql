WITH tidy AS (
  SELECT lower(substr(contact_email, instr(contact_email, '@') + 1)) AS domain
  FROM choir_members
  WHERE contact_email IS NOT NULL
)
SELECT domain, COUNT(*) AS address_count
FROM tidy
WHERE domain LIKE '%.com%'
GROUP BY domain
ORDER BY domain;
