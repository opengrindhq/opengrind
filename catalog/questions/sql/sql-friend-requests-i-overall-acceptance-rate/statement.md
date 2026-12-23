Riders in a bike-share scheme can ask each other to be buddies. Each row of `buddy_requests` is one request: `sender_id` asked `receiver_id` on `sent_on`. Each row of `buddy_acceptances` is one acceptance: `receiver_id` said yes to `sender_id` on `accepted_on`. No column is ever NULL.

A pair is a sender and a receiver, in that order. Rider 10 asking rider 20 is a different pair from rider 20 asking rider 10. The same pair can have several rows in either table, but it counts once.

A pair is requested if it appears in `buddy_requests`. A requested pair is accepted if it also appears in `buddy_acceptances`, whatever the dates. An acceptance for a pair that was never requested does not count.

Return the number of accepted pairs divided by the number of requested pairs, rounded to two decimal places. If there are no requests, return 0.

## Output

One row with one column, `accept_rate`.
