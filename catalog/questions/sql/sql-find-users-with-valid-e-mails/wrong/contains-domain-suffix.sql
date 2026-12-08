SELECT account_id, email
FROM mail_accounts
WHERE email LIKE '%@mailhub.test%'
  AND substr(email, 1, 1) GLOB '[a-zA-Z]'
  AND substr(email, 1, instr(email, '@') - 1) NOT GLOB '*[^a-zA-Z0-9_.-]*'
ORDER BY account_id;
