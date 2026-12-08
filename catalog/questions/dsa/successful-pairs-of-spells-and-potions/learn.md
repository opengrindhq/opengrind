## Pattern

Counting matches for many items against one sorted list, where the matches form a tail of that list.

## Key insight

Sort the potions. For a fixed spell, the working potions are all the ones at or above some strength, so they sit together at the end. Find where that block starts with a search, and the count is what remains.

## Questions that lead there

1. How many pairs does the direct check examine when both lists are at their largest?
2. For one spell, which potions work? Is there a pattern in their strengths?
3. If the potions were in order, where would the working ones sit?
4. How would you find the first working potion quickly?
5. Why compare products rather than divide the target by the spell?

## Traps

- **Strict comparison.** Ask: "What should happen when the product equals success exactly?" Let them run `trap-strict`.
- **Searching an unsorted list.** Ask whether a search can rule out half the list when the list has no order. Let them run `trap-unsorted`.

## Prerequisites

- Sorting a list and comparing neighbours.
- Binary search over a sorted array.
