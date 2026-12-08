Given a list of positive integers, find every Pythagorean triple in it. A triple is three different values `a`, `b`, `c` with `a < b < c` and `a * a + b * b = c * c`.

Each triple must use three different values from the list. A value that appears several times in the list counts once, so each triple is reported once.

Return every triple as `[a, b, c]`, with the values in increasing order. The outer list can be in any order. Return an empty list if there is no triple.

## Constraints

- `1 <= len(nums) <= 100000`
- `1 <= nums[i] <= 1000`
