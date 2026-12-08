## Pattern

A window of recent items, with a table that finds a close value by its bucket, so each check looks at only a few keys.

## Key insight

Cut the values into buckets of width value_diff + 1. Two values in one bucket are always within value_diff of each other, so a bucket needs only its latest value. A partner for a value can only be in its own bucket or in one of the two neighbouring buckets. Keep only the last index_diff values, and remove any that fall out of the window.

## Questions that lead there

1. For each value, which other values could it pair with? How many are there for a long list?
2. Two values in the same stretch of width value_diff + 1: how far apart can they be at most?
3. If a value is in bucket 5, which buckets can hold a value close enough to it?
4. If a second value lands in a bucket that already holds one from the window, what do you know?
5. When a value falls out of the window, what do you have to remove?
6. When the only candidate is in a neighbouring bucket, is being there enough, or must you compare the values?

## Traps

- **Never removing old values.** Ask: "Is a value at the start of the list still within index_diff of the current one?" Let them run `bucket-trap-far-repeat`.
- **Only comparing neighbours in sorted order.** Ask: "What if a third value sits between the two in sorted order?" Let them run `far-middle`.
- **Rounding toward zero for negative values.** Ask: "Which bucket does -1 land in, and which does 1 land in?" Let them run `around-zero-buckets`.
- **Subtracting in 32-bit integers.** Ask: "What is the largest possible difference between two values?" Let them run `overflow-far`.

## Prerequisites

- Hash tables for finding a stored key quickly.
- Integer division that rounds down, including for negative numbers.
- Keeping a window of the last few items.
