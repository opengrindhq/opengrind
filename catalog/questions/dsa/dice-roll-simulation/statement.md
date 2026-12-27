A die has six faces, numbered 1 to 6. You roll it `n` times and write down the faces in order.

Each face has a limit on how many times it may come up in a row. `roll_max[0]` is the limit for face 1, `roll_max[1]` for face 2, and so on up to `roll_max[5]` for face 6. A face may come up more often than its limit in all, as long as no single run of it is longer.

In the picture there are three rolls, and `roll_max = [1, 2, 3, 1, 2, 3]`.

<figure data-figure="question"></figure>

Given the integer `n` and the list `roll_max`, return how many different sequences of `n` rolls keep every limit. Two sequences are different when at least one roll differs. The count can be huge, so return it modulo 10^9 + 7.

## Constraints

- `1 <= n <= 5000`
- `roll_max.length == 6`
- `1 <= roll_max[i] <= 15`
