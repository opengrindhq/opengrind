SELECT DISTINCT lower(a.mail_address) AS address
FROM choir_members a
JOIN choir_members b
  ON lower(a.mail_address) = lower(b.mail_address)
 AND a.singer_id <> b.singer_id;
