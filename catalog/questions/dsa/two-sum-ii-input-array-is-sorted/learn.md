## Pattern

Finding a pair in a sorted list that hits a target, by walking inwards from both ends.

## Key insight

In a sorted list, a sum that is too small can only grow by moving the left end right, and a sum that is too big can only shrink by moving the right end left. Each step rules out a whole row of pairs.

## Questions that lead there

1. If the sum is too small, which values can you rule out?
2. Why is the last value useless once it is too big to pair with the first?
3. How many pairs does checking every combination make at 30,000 values?
4. What does a list with equal values change about the search?
5. Where should the two positions start?

## Traps

- **Checking every pair.** Ask how many pairs 30,000 numbers make. Let them run `tail-pair-one`.
- **Searching for a partner and missing the last value.** Ask which positions the search can reach. Let them run `last-is-partner`.
- **Using one position twice.** Ask what a search for the partner finds when the partner is the value itself. Let them run `equal-values`.
- **Equal values at two positions.** Ask whether two equal values in different places can pair. Let them run `duplicates-in-middle`.

## Prerequisites

- Sorted lists and what order means for sums.
- Index arithmetic, and 1-based positions.
