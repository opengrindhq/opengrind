You get a list of integers, `numbers`, sorted from smallest to largest, and a number `target`.

Find two different positions in the list whose values add up to `target`. Positions start at 1. Return the two positions as `[index1, index2]`, where `index1` is smaller than `index2`.

A position can't be used twice. Each input has exactly one such pair. Your solution must use only constant extra space.

## Constraints

- `2 <= numbers.length <= 3 * 10^4`
- `-1000 <= numbers[i] <= 1000`
- `numbers` is sorted in non-decreasing order.
- `-1000 <= target <= 1000`
