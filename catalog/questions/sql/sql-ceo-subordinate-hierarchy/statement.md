A ferry line keeps one row for each crew member in `crew_members`. Each member reports to one other member, named by `reports_to`, which holds the `member_id` of that superior. The top member of the chart reports to nobody, so `reports_to` is NULL for exactly one row when the table has rows, and for no other row. Every other `reports_to` value matches the `member_id` of a row in the table. `pay_per_shift` is the whole pounds that member is paid for one shift. It is never NULL.

Read the chart from the top member downwards. The top member is at depth 0. A member who reports directly to the top is at depth 1, a member who reports to them is at depth 2, and so on. Charts can be uneven, so members on different branches can sit at different depths.

For every member below the top, give their name, their depth, and the chain pay total. The chain pay total is the sum of `pay_per_shift` over the top member and every member on the path down to this member, including the member themselves. The top member is not reported. A member with nobody reporting to them is still reported.

Each member appears once. Two members can share a name, and two members can have the same total. Keep every such row. If the table holds only the top member, or is empty, nothing is reported.

## Output

Three columns: `member_name`, `depth_level`, `chain_pay_total`. One row for each member below the top. The rows can come in any order.
