## Pattern

Bitmask dynamic programming: one least total for each set of taken positions.

## Key insight

What is left to do depends only on which positions are taken. So each set needs just its least total, and the next group can always be the one that holds the first free value.

## Questions that lead there

1. Show `question`. What does a group cost, and which values may not share one?
2. How could you be sure to find the best split, with no cleverness at all? Show `every-deal`, then step through it.
3. Look at the lower half of the rows. What did they tell you that the upper half didn't?
4. The first value has to be in some group. If you always settle that group first, how often does each split come up?
5. Now take six values in pairs. Four of them are taken. In how many ways could that have happened?
6. Does the rest of the work change with the way those four were paired?
7. So which of those totals is worth keeping? Show `taken-sets`, then step through it.
8. Two values can be equal. So what should a set hold, values or positions? How can one integer hold it?
9. In what order can you go through those integers, so that a set's total is final before you build on it?
10. What does it mean if the full set is never reached?

## Traps

- **Sorting and cutting into blocks.** Ask: "Where do two equal values land after sorting?" Let them run `repeat-trap`.
- **Taking the cheapest partner each time.** Ask: "Who is left for the others?" Let them run `shuffled-eight`, where it gives 6 and the answer is 4.
- **Pricing a group that holds two equal values.** Let them run `values-at-limit`, where it gives 0 and the answer is 6.
- **Keeping the last total for a set, not the least.** Let them run `interleaved`, where it gives 4 and the answer is 2.
- **Returning 0 or infinity when no split exists.** Let them run `too-many-copies`.

## Prerequisites

- Setting and testing one bit of an integer.
- Listing every way to choose some items from a list.
- Filling a table from smaller cases to larger ones.
