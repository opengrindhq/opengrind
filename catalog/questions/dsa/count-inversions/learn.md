## Pattern

Merge sort that counts while it merges: pairs across two sorted runs are counted many at a time.

## Key insight

When a right value goes out of a merge first, every left value still waiting is greater than it and came before it. One comparison counts all of those inversions.

## Questions that lead there

1. Show `question`. Which pairs here are inversions? Do the two values have to be neighbours?
2. How would you count them with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 values?
4. Suppose each half were already sorted. Show `one-merge` at its start. Which pairs are still left to count?
5. The first right value is smaller than the first left value. What does that say about the rest of the left half? Take one step.
6. So how many inversions does one jump add? Step through the rest.
7. Why does a left value that goes out first add nothing?
8. We sorted each half first. Why didn't that spoil the pairs across the middle?
9. Where do the sorted halves come from? Show `whole-sort`, then step through it.
10. Look at the grid at the end. Could a pair be missed, or counted twice?

## Traps

- **Only neighbours.** Ask whether an inversion must sit side by side. Let them run `adjacent-trap`.
- **Counting equal values.** Ask which 2 should go out first when both fronts are 2. Let them run `equal-trap`.
- **Adding one per jump.** Ask how many values were still waiting on the left. Let them run `sorted-halves`.
- **Counting in a 32-bit integer.** Ask how many pairs 100,000 values make. Let them run `max-size-descending`.

## Prerequisites

- Merging two sorted lists into one.
- Counting pairs with a double loop, and why that gets slow.
