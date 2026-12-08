## Pattern

Count first, then read the items back in their original order.

## Key insight

A count answers "is this distinct?" and an ordered walk answers "which one is the k-th?". Keeping these two jobs apart means each one is simple. The counts go in a table, and the array itself is read again for order.

## Questions that lead there

1. Pick a string that appears twice. Is it distinct? Pick one that appears once. What do you need to know to decide?
2. How many times must you look at each string to get its count?
3. If you know every count, do you still need the array to find the order?
4. When you walk the array a second time, which list do you walk: the array, or the table of counts?
5. What should you return when there are fewer than k distinct strings?

## Traps

- **Sorting the answers.** Ask: "In what order does the question list the distinct strings?" Let them run `sorted-order-trap`.
- **Keeping repeated strings.** Ask whether a string that appears twice is distinct. Let them run `repeat-counts-trap`.
- **Too few distinct strings.** Ask what the answer is when k is bigger than the number of distinct strings. Let them run `too-few-distinct`.

## Prerequisites

- Hash maps or dictionaries: storing a value under a key and reading it back.
- Walking an array in order and stopping early.
