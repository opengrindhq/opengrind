## Pattern

Dynamic programming over the last value kept, where each state records the fewest changes that reach it.

## Key insight

Which value you keep now decides what is possible later, so a single greedy choice is not enough. But the state only needs the last value and the changes so far. For a given last value, you only ever need the cheapest way to reach it. And when a value must change, the smallest replacement above the last value is always the best one.

## Questions that lead there

1. Which values in `arr1` can stay as they are, and which ones break the order?
2. If you keep a value, what does the next value have to beat?
3. Can keeping a value now make a later value impossible to fix?
4. What information about the array so far is enough to decide the next value?
5. For two ways of reaching the same last value, which one should you keep?
6. Among the values in `arr2` above the last value, which one is always the best to replace with? Why?

## Traps

- **Keeping whatever fits.** Ask what happens to the next value when you keep a large one. Let them run `greedy-trap`.
- **Taking the first replacement that fits.** Ask whether a bigger replacement leaves room later. Let them run `firstfit-trap`.

## Prerequisites

- Dynamic programming over one dimension, with a map from state to best cost.
- Binary search on a sorted array, and what "smallest value above x" means.
- Thinking about why a greedy choice is or is not safe.
