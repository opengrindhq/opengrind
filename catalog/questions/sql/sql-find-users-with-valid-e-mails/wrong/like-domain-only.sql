SELECT account_id, email
FROM mail_accounts
WHERE email LIKE '%@mailhub.test'
  AND email GLOB '[a-zA-Z]*'
ORDER BY account_id;
