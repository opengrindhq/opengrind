Each row of `studio_payments` is one payment to a pottery studio. `member_code` is the member who paid. `paid_on` is the day, as text in the form 'YYYY-MM-DD'. `amount` is what they paid. No column is ever NULL. A member can pay more than once on the same day.

A member's day total is the sum of their payments on that day.

A run is a block of one member's paid days. For every day after the first:

- it is exactly one calendar day after the day before it in the block;
- its day total is higher than that earlier day's total. An equal total ends the run.

A run is as long as it can be: it takes in every day that fits.

Find every run of at least three days. Report a longer run once, as a whole. A member can have several runs.

## Output

Three columns: `member_code`, `run_start` (the first day of the run) and `run_end` (its last day). One row for each run, in order of `member_code`, then `run_start`, both ascending. If there are no such runs, the result is empty.
