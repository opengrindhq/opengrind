## Pattern

Count the choices instead of listing them: when order doesn't matter, try each count once and keep the different results in a set.

## Key insight

Once you know how many items are worth a, the rest must be worth b, so the total is fixed. That leaves only k + 1 cases.

## Questions that lead there

1. Show `question`. What are you free to decide, and what is fixed?
2. How would you find every total with no cleverness at all? Show `every-pick`, then step through it.
3. Three items gave eight picks. How many would 5,000 items give?
4. Two picks at the bottom both add up to 11. What do they have in common?
5. If I tell you only how many items are worth 5, can you work out the total?
6. What is the smallest that count can be, and the largest? So how many cases are there? Show `one-per-count`, then step through it.
7. Can two different counts ever give the same total? Show `same-value`, then step through it.
8. When a is smaller than b, in what order do the totals come out?

## Traps

- **Stopping the loop one short.** Ask: "Does your loop ever pick only items worth a?" Let them run `skip-all-a-trap`.
- **Keeping repeated totals.** A plain list returns 12 four times when both values are 4. Let them run `example-3`.
- **Returning the totals in the order they were found.** Ask what happens when a is the smaller value. Let them run `example-1`.

## Prerequisites

- A loop over a range that includes both ends.
- What a set does with a value it already holds.
- Sorting a list of integers.
