A die has six faces, numbered 1 to 6. A player rolls it `n` times and writes the faces down in order. Limits apply to repeats: `roll_max[0]` is the limit for face 1, `roll_max[1]` for face 2, and so on. A face may come up in a row at most that many times, and after that it must change.

Count the sequences of `n` rolls that obey these limits. Two sequences are different when at least one roll differs.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 5000`
- `roll_max.length == 6`
- `1 <= roll_max[i] <= 15`
