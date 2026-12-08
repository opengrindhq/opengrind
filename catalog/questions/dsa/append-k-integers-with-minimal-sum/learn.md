## Pattern

Pick the smallest available items in order, where the available items are the gaps in a sorted list.

## Key insight

The total is smallest when the appended numbers are the k smallest positive numbers not already in the list. Any gap in the sorted values holds free numbers, and taking them from the lowest gap upward is the greedy order. If the gaps run out before k, the rest come just after the largest value. Each run of consecutive free numbers has a closed-form sum, so no number needs to be counted one at a time.

## Questions that lead there

1. Which positive numbers would you append first, if none of the list's values were in the way?
2. If a value like 7 is already in the list, what changes about the first free numbers?
3. Suppose you have the list sorted. How many free numbers lie between two neighbouring values?
4. Why can't a later, larger gap give a smaller total than an earlier one?
5. Once the gaps are used up, where do the remaining free numbers start?
6. How do you add up a run of consecutive numbers without a loop?

## Traps

- **Ignoring the list.** Ask what happens if the list already holds 2 and 3. Let them run `taken-below-k`.
- **Stopping after the last gap.** Ask where free numbers exist once the largest value has been passed. Let them run `tail-trap`.
- **Treating a repeated value as a new gap.** Ask what the gap is between two equal values. Let them run `repeated-values`.

## Prerequisites

- Sorting a list and skipping repeats.
- Sum of consecutive whole numbers.
- Choosing the cheapest available item at each step.
