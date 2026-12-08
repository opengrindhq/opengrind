A choir keeps one row for each member in `choir_members`. `singer_id` is the member's number and is unique. `mail_address` is the email address the member gave, and it is NULL when no address is on file. Two members can give the same address.

Letter case does not matter for an address. Two spellings that differ only in capitals are the same address.

Return each address that appears on two or more rows. Give it in lower case, and list each address only once, even when it is on three or more rows. Rows with no address are ignored, so two missing addresses never count as a duplicate of each other.

If no address repeats, return no rows.

## Output

One column, `address`, with one row for each repeated address, in lower case. Each address appears once. The rows can come in any order.
