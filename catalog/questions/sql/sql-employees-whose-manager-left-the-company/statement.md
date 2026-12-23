A bakery keeps one row for each baker in `bakers`. `baker_id` is unique. `annual_pay` is the yearly pay in pounds and is never NULL.

`lead_baker_id` is the `baker_id` of the baker's lead. It is NULL for a baker who has no lead at all. When a lead leaves the bakery, their row is removed, but the bakers they led keep the old id. So `lead_baker_id` may hold an id that no row of `bakers` has.

Return every baker who is paid under 30000 and whose lead has left. A baker paid exactly 30000 is not included, and neither is a baker with no lead at all.

## Output

Two columns, `baker_id` and `baker_name`, with one row for each such baker, in ascending order of `baker_id`.
