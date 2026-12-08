You are given a string `num` of digits. It stands for a non-negative whole number with no leading zeros, except that `num` may be just `0`. You may delete any digits you like, and each deletion costs one step. The digits that remain, read in their original order, form a number. If every digit is deleted, nothing is left, and that counts as the number `0`.

Leading zeros in what remains are fine: `025` reads as `25`.

Find the fewest deletions that leave a number divisible by `25`.

## Constraints

- `1 <= num.length <= 100`
- `num` contains only the digits `0` to `9`.
- `num` has no leading zeros, unless `num` is just `0`.
