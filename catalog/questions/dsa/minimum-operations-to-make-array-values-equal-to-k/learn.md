## Pattern

A set of the different values above a bound, counted without carrying the operations out.

## Key insight

The entries above an allowed `h` all hold the largest value, so one operation removes at most one different value above `k`. Going to the next value down, or to `k`, removes exactly one. So the answer is how many different values are above `k`. If any entry is below `k`, the answer is -1, because operations never raise an entry.

## Questions that lead there

1. Show `question`. Can an operation ever raise an entry? What does that say about an entry below k?
2. Show `pick-h`, then go to its second stage. Why is h = 5 not allowed?
3. If h is allowed, which value do all the entries above it hold?
4. Go to the third stage. h = 7 is allowed, so what did it gain? Which h would do better?
5. Show `one-at-a-time`, then go through its stages. How many of the different values does each operation cross out?
6. Could any operation cross out two? Why is 3 never crossed out?
7. Do you need to lower anything to know the number of operations? What would you keep instead?
8. Show `below-k`, then step through it. Why can the code stop at the 1?

## Traps

- **Forgetting the entries below k.** Ask: "How would a 1 ever become a 2?" Let them run `has-smaller-element`, where the answer is -1.
- **Counting k itself.** Ask: "How many operations does an entry already at k need?" Let them run `already-all-k`, where the answer is 0.
- **Counting entries, not values.** Ask: "If two entries are equal, do they need an operation each?" Let them run `multiple-duplicates-valid`, where the answer is 2, not 4.
- **Expecting k to be in the array.** Counting every different value and taking one off for k goes wrong when no entry is k. Let them run `all-elements-greater-no-k`, where the answer is 3, not 2.

## Prerequisites

- Using a set to keep each value once.
- Reading an array one entry at a time.
