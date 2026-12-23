A council picks three delegates for a meeting, one from each of three lists: `north_delegates`, `south_delegates` and `reserve_delegates`. Each row is one entry, and `delegate_name` is never NULL.

Return every way to pick one entry from each list so that the three names are all different. No two of them may be the same.

- Names are compared exactly as stored. `'Ada'`, `'ada'` and `'Ada '` with a space at the end are three different names.
- A name can be in one list more than once. Each entry counts on its own, so the same three names can come back in more than one row.
- `entry_id` only numbers the rows of one list. It links nothing across the lists.

If any list is empty, return no rows.

## Output

Three columns, in this order: `north_name`, `south_name` and `reserve_name`, the names picked from each list. Order the rows by `north_name`, then `south_name`, then `reserve_name`, all ascending, in plain text order, where every capital letter comes before every small one.
