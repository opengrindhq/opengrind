SELECT account_id, email
FROM mail_accounts
WHERE email IS NOT NULL
  AND instr(email, '@') > 1
  AND substr(email, 1, 1) GLOB '[a-zA-Z]'
  AND substr(email, 1, instr(email, '@') - 1) NOT GLOB '*[^a-zA-Z0-9_.-]*'
  AND substr(email, instr(email, '@') + 1) = 'mailhub.test'
ORDER BY account_id;
