A crew's early and late shifts trade places. The table `crew_rota` has one row for each crew member. `shift_slot` is usually `early` or `late`. It is NULL when no shift is set yet, and it may hold another value, such as `Off`.

Return every crew member with the shift swapped:

- `early` becomes `late`, and `late` becomes `early`.
- Any other value, including NULL, comes back exactly as stored.

Only return the swapped rows. Do not change the table. If the table is empty, return no rows.

## Output

Three columns: `crew_id`, `member_name` and `shift_slot`, which holds the swapped value. Sort the rows by `crew_id`, smallest first. No two members share a `crew_id`.
