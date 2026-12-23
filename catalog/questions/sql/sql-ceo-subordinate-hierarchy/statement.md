A ferry line keeps one row for each crew member in `crew_members`. `reports_to` holds the `member_id` of the member's superior. Exactly one member, the top, reports to nobody, and only their `reports_to` is NULL. Everyone else's chain of superiors leads up to the top. `pay_per_shift` is the member's pay for one shift in whole pounds, and is never NULL.

The top member is at depth 0. A member who reports to the top is at depth 1, a member who reports to them is at depth 2, and so on. Branches can have different depths.

For every member below the top, return their name, their depth and their chain pay total. The chain pay total is the sum of `pay_per_shift` from the top member down to this member, counting both.

Two members can share a name, a depth and a total. Each still gets a row. If the table is empty or holds only the top member, the result has no rows.

## Output

Three columns: `member_name`, `depth_level` and `chain_pay_total`. Rows can come in any order.
