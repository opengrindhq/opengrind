A bike-share scheme runs a rider buddy programme. Each row of `buddy_requests` is one request: `sender_id` asked `receiver_id` to be their buddy, on `sent_on`. Each row of `buddy_acceptances` is one acceptance: `receiver_id` accepted the request from `sender_id`, on `accepted_on`. Neither table has a NULL in its id columns. A pair is a sender and a receiver, in that order, so rider 10 asking rider 20 is a different pair from rider 20 asking rider 10. The same pair can appear in a table more than once.

A pair counts as requested if it appears in `buddy_requests` at least once. A requested pair counts as accepted if it also appears in `buddy_acceptances` at least once. An acceptance for a pair that was never requested does not count.

Return one number: the number of accepted pairs divided by the number of requested pairs, rounded to two decimals. Each pair counts once, however many rows it has. If no pair was requested, return 0.00.

## Output

One column, `accept_rate`, with exactly one row. The row order does not matter.
