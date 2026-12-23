Each row of `mail_accounts` is one account. `email` is the address as typed, or `NULL` when the account never gave one. Two accounts can have the same address.

Return the accounts whose address is valid. An address is valid when all of these hold:

- It has an @ with at least one character before it.
- The first character is an English letter, `a` to `z` or `A` to `Z`.
- Every character before the @ is an English letter, a digit, an underscore, a dot or a dash.
- The text after the @ is exactly `mailhub.test`, in lower case.

A `NULL` address is never valid.

## Output

Two columns, `account_id` and `email`, with one row for each valid account. Sort by `account_id`, smallest first.
