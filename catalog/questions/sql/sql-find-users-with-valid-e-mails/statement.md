A sign-up form stores the e-mail address each account typed. Each row of `mail_accounts` is one account. `email` holds that address as typed, or NULL when the account never gave one. Each account is judged on its own address, and two accounts may hold the same address.

An address is valid only when all four rules hold:

- It has an @ sign, and at least one character comes before it.
- The first character before the @ is an English letter (a to z), upper or lower case.
- Every character before the @ is an English letter (a to z, either case), a digit, an underscore, a dot, or a dash.
- The part after the @ is exactly `mailhub.test`, in lower case, with nothing before or after it.

An account whose e-mail is NULL is never valid. Return `account_id` and `email` for every valid account.

## Output

Two columns, `account_id` and `email`, with one row for each valid account. Rows are sorted by `account_id` in ascending order. `account_id` is unique, so there is only one possible order.
