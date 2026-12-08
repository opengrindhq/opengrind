## Pattern

Search over the answer. The value you want is somewhere in a known range, and a check tells you which half to keep.

## Key insight

Counting the cells at most a value is cheap, and the count only grows as the value grows. So the k-th smallest is the smallest value whose count reaches k, and halving the range finds it.

## Questions that lead there

1. What's the simplest way to find the answer? How many cells would you have to look at?
2. Can you count the cells at most some value without listing the grid?
3. As the value grows, does that count go up, down, or stay put?
4. If the count at a value is already at least k, what do you know about every bigger value?
5. How many steps does it take to narrow a range of 9 × 10^8 values down to one?

## Traps

- **Capping every row at m.** Rows are n cells long. Let them run `wide-table-trap`.
- **Asking for more than k cells.** The answer needs at least k. Let them run `two-by-two-smallest`.
- **Moving the low end to mid.** The loop never ends when the range is two values wide. Let them run `one-row`.

## Prerequisites

- Integer division and the floor of a quotient.
- The idea of a monotone check: a yes at one value means yes for every larger value.
