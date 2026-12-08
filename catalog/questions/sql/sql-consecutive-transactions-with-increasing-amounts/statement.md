A pottery studio keeps one row for each payment. Each row of `studio_payments` is one payment made by one member. `member_code` names the member, `paid_on` is the day of the payment as text such as '2026-03-07', and `amount` is the pounds paid in that payment. No column is ever NULL. A member can make several payments on one day, and a member can have no payment on most days.

The day total of a member is the sum of all their payments on one day. Only days on which the member paid have a day total.

A run is a block of days for one member that follows three rules:
- The days are consecutive calendar days. Each day is exactly one calendar day after the day before it in the block. A day without a payment breaks the block.
- Each day total is strictly greater than the day total of the day before it in the block. An equal total breaks the block.
- The run cannot be extended. The day before its first day and the day after its last day do not fit the rules above, so the run stops there.

Report each run of at least three days, once. A run longer than three days is reported once, and its shorter parts are not reported. A member can have several runs. Runs never join the payments of two different members.

For each run, give `member_code`, `run_start` (the first day of the run) and `run_end` (the last day of the run). If no run qualifies, return no rows.

## Output

Three columns: `member_code`, `run_start`, `run_end`. One row for each run, in order of `member_code` ascending, then `run_start` ascending.
