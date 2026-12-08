SELECT lower(substr(contact_email, instr(contact_email, '@') + 1)) AS domain, COUNT(*) AS address_count
FROM choir_members
WHERE contact_email IS NOT NULL
  AND substr(contact_email, instr(contact_email, '@') + 1) GLOB '*.com'
GROUP BY domain
ORDER BY domain;
