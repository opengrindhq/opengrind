## Pattern

A process that shrinks a list one step at a time, done on the list itself.

## Key insight

Each round only needs the neighbour to the right of each position. Going left to right, that neighbour is still the old value when the position is updated. So one array can carry every round, and the list shrinks by one each time.

## Questions that lead there

1. How many rounds does a list of n digits take? How many pairs does the first round read?
2. Does a round need the old values of the array, or only the values it has just written?
3. If you write nums[i] before reading nums[i + 1], what do you read?
4. Which direction keeps the right neighbour intact?
5. What should the array look like when the rounds are over?

## Traps

- **Forgetting the remainder.** Ask what range the answer must be in, and what a sum of 9 and 9 gives. Let them run `carry-pair`.
- **Missing the last pair.** Ask whether the last two neighbours are ever combined. Let them run `skipped-tail`.
- **Recomputing the same values.** Ask how many calls the recursion makes for 1000 digits. Let them check `random-large`.

## Prerequisites

- Arrays and index arithmetic.
- Modulo arithmetic on small numbers.
