## Tally the sizes, then walk down

The answer x can only be between 0 and n, because no more than n values can be at least x. And as x rises, the count of values at least x can only fall. So instead of counting for each x separately, make one tally and read every count from it.

Put each value into a bucket for its size. A value above n can go in the bucket for n, since x never goes above n, so the buckets have n + 1 slots.

Then walk x from n down to 0. Add the bucket for x to a running total. That total is the count of values at least x. The first x where the total equals x is the answer. If none matches, the answer is -1.

The tally is one pass over the list, and the walk is one pass over the buckets. The time is linear in n, and the space is linear too.

## Walk through an example

Take `nums = [7, 1, 5, 4]`, so n = 4. Cap the values at 4: the buckets hold one value at 1, and three values at 4 (7, 5 and 4 all fold in).

| x | Bucket at x | Running total | Equal to x? |
|---|---|---|---|
| 4 | 3 | 3 | no |
| 3 | 0 | 3 | yes |

The answer is 3.

## Why not count for every x

Counting from scratch for each x means a full pass per candidate, which is slower. The tally pays for one pass and then reads every count in turn.
