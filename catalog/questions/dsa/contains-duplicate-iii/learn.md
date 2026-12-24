## Pattern

A sliding window of recent numbers, kept in a hash map by bucket, so each number looks in only three places for a close value.

## Key insight

Cut the integers into buckets of width value_diff + 1. Two numbers in one bucket are always close enough. A partner can only be in the number's own bucket or in one of the two next to it. The map holds only the last index_diff numbers.

## Questions that lead there

1. Show `question`. Which earlier numbers could the 12 pair with, by position alone?
2. How would you find a pair with no cleverness at all? Show `compare-each`, then step through it.
3. How many comparisons is that when the list has 100,000 numbers and index_diff is just as large?
4. Show the start of `three-rows`. How far apart can two numbers in one row be?
5. Which rows can hold a number within 3 of 9? Step once and look at the grey numbers.
6. Step to the 12. The 9 is only 3 away in value. Why is it no longer kept?
7. If a number lands in a bucket that already holds one, what do you know? Step to the end.
8. If the only number found is next door, is that enough? Show `next-door`, then step through it.
9. Why does a bucket never need to hold two numbers?

## Traps

- **Never removing old numbers.** Ask: "Is the first 7 still close enough in position when the last one arrives?" Let them run `bucket-trap-far-repeat`.
- **Removing one step too late.** Ask: "After this position, which number is too far back for the next one?" Let them run `just-outside-window`.
- **Taking a number next door as a pair without comparing.** Ask: "How far apart can two numbers in touching rows be?" Let them run `two-far-apart`.
- **Rounding toward zero for negative values.** Ask: "Which bucket does -1 land in, and which does 1?" Let them run `around-zero-buckets`.
- **Only comparing neighbours in sorted order.** Ask: "What if a third value sits between the two in sorted order?" Let them run `far-middle`.

## Prerequisites

- Hash maps for finding a stored key quickly.
- Integer division that rounds down, for negative numbers too.
- Keeping a window of the last few items.
