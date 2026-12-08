## Pattern

When the values are small, count them instead of sorting them.

## Key insight

The sums are whole numbers from 1 to 100,000. A count for each value tells you which positions in the sorted list each value owns. Only the part of a value's block that falls inside the window adds to the answer.

## Questions that lead there

1. How many contiguous pieces does an array have, and how many sums would you have to list?
2. What is the largest any one sum can be?
3. If you knew how many sums equal 5, could you tell which positions they take?
4. When you walk the values in order, how do you know which positions you have reached?
5. What if only part of a value's block lies inside the window?

## Traps

- **Dropping repeated sums.** Ask: "If two pieces have the same sum, how many positions does it take?" Let them run `repeated-sums`.
- **Adding a whole block.** Ask: "If the window starts in the middle of a value's block, how many of its copies count?" Let them run `all-ones-range`.
- **Forgetting the modulo.** Ask how large the true total can get with 1000 large elements. Let them run `large-all-hundreds`.
- **Mixing up the 1-based positions.** Ask which position the first sum sits at. Let them run `single-rank`.

## Prerequisites

- Contiguous subarrays and their sums.
- Sorting, and what a sorted list of positions means.
- Modular arithmetic for large totals.
