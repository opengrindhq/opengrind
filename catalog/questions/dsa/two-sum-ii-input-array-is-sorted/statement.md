You get a list of integers, `numbers`, sorted from smallest to largest, and an integer, `target`. Values can repeat.

Find two different positions whose values add up to `target`. Exactly one pair of positions works.

<figure data-figure="question"></figure>

Positions start at 1. Return the two as `[index1, index2]`, the smaller position first.

Use only constant extra space.

## Constraints

- `2 <= numbers.length <= 3 * 10^4`
- `-1000 <= numbers[i] <= 1000`
- `numbers` is sorted in non-decreasing order.
- `-1000 <= target <= 1000`
- Exactly one pair of positions adds up to `target`.
