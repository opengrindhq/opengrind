A choir keeps one row for each member in `choir_members`. `singer_id` is the member's number, different on every row. `mail_address` is the email address the member gave, or NULL when there is none on file. Several members can give the same address.

Return each address that appears on two or more rows.

- Letter case does not matter: spellings that differ only in capitals are the same address.
- Rows with no address are ignored. They never count as repeats of each other.

## Output

One column, `address`, in lower case. Each repeated address appears once, even when it is on three or more rows. The rows can come in any order. If no address repeats, return no rows.
