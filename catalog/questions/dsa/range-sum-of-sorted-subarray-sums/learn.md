## Pattern

When the sorted values come from a small range, count them instead of sorting them. The counts say which positions each value fills.

## Key insight

Equal sums stand side by side in the sorted list. If `seen` sums are smaller than `v` and `c` sums equal `v`, then `v` fills positions `seen + 1` to `seen + c`. Only the part of that block from `left` to `right` adds to the answer.

## Questions that lead there

1. How many contiguous pieces does `[2, 1, 3]` have? How do you get the sum of `[2, 1]` from the sum of `[2]`? Show `list-and-sort`, then step through it.
2. With 1,000 elements, how many sums would that list store and sort?
3. What is the largest sum any piece can have? How many different values is that at most?
4. If we only count the sums, what happens when 3 comes up a second time? Show `tally` and step to its last step.
5. Two sums are smaller than 3, and two sums equal 3. Which positions does 3 fill?
6. We want positions 2 to 4. How much does each value add? Show `walk`, and ask before each step.
7. What if only part of a value's block is wanted? Show `whole-block` and let them say why 7 is wrong.
8. Which part of the work got cheaper, and which part stayed at O(n²)?

## Traps

- **Adding a whole block.** Ask: "The value 1 fills positions 1 to 3 and we want 2 to 5. How many of its positions count?" Let them run `all-ones-range`: the answer is 6, not 7.
- **Dropping repeated sums.** Ask: "If two pieces have the same sum, how many positions does it take?" Let them run `repeated-sums`: the answer is 2, not 3.
- **Forgetting the modulo.** Ask how large the true total can get with 1,000 elements of 100. Let them run `large-all-hundreds`.
- **Counting positions from 0.** Ask which position the smallest sum has. Let them run `single-rank`: position 6 is the last one, so an answer of 0 means the code looked past the end.

## Prerequisites

- Contiguous pieces of an array (subarrays) and their sums.
- Sorting, and positions in a sorted list.
- Taking a large total modulo a number.
