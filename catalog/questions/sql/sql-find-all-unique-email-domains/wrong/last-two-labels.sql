SELECT domain, COUNT(*) AS address_count
FROM (
  SELECT CASE WHEN length(d) - length(replace(d, '.', '')) >= 2
              THEN substr(d, instr(d, '.') + 1)
              ELSE d END AS domain
  FROM (
    SELECT lower(substr(contact_email, instr(contact_email, '@') + 1)) AS d
    FROM choir_members
    WHERE contact_email IS NOT NULL
  )
)
WHERE domain LIKE '%.com'
GROUP BY domain
ORDER BY domain;
