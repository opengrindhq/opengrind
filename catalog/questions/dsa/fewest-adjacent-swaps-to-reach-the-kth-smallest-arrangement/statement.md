You are given a string `num` of digits and an integer `k`. An arrangement is a string made by reordering the digits of `num`. Take the arrangements that are larger than `num` as numbers, leave out repeats, and sort them from smallest to largest. The `k`th one, counting from 1, is the target.

Return the fewest swaps needed to turn `num` into the target. A swap exchanges the digits in two neighbouring positions.

## Constraints

- `2 <= num.length <= 1000`
- `1 <= k <= 1000`
- `num` consists only of digits.
- Every input has at least `k` arrangements larger than `num`.
