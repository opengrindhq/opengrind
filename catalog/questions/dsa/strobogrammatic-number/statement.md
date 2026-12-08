You are given a string `num` of decimal digits. Imagine turning the whole number upside down, so that it is rotated a half turn.

Some digits look like a valid digit when turned: `0`, `1` and `8` look the same, `6` turns into `9`, and `9` turns into `6`. The other digits cannot be turned into anything.

Return `true` if the turned number reads exactly as `num` does, and `false` otherwise.

## Constraints

- `1 <= num.length <= 50`
- `num` contains only the digits `0` to `9`.
- `num` has no leading zero, unless it is exactly `0`.
