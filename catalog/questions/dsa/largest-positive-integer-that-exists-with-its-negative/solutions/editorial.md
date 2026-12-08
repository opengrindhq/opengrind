## Look up each value's negative

Only a positive value can be `k`, and the only partner that matters for it is `-k`. So the job is to find the largest positive value whose negation is also in the list.

Put every value into a lookup set first. Then go through the list once. For each positive value, ask the set whether its negative is there. If it is, keep the largest such value. If no value passes, the answer stays at -1.

The set answers each check in one step, so the whole job is one pass to fill the set and one pass to check. The time is linear in the list length, and the space is linear too, because the set holds every value.

## Walk through an example

Take `nums = [-4, -6, 3, 6, 2]`. The set holds -4, -6, 3, 6 and 2.

| Value | Positive? | Negative in set? | Best so far |
|---|---|---|---|
| -4 | no | skipped | -1 |
| -6 | no | skipped | -1 |
| 3 | yes | no (-3 is absent) | -1 |
| 6 | yes | yes (-6 is present) | 6 |
| 2 | yes | no (-2 is absent) | 6 |

The answer is 6.

## Why not start the best value at 0

The statement asks for -1 when no pair exists. Starting the best value at 0 would return 0 instead. Starting at -1 gives the right answer in both cases.
