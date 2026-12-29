You get a string `s` made only of the characters `0` and `1`, and a positive integer `n`. Check whether the binary spelling of every whole number from 1 to `n` appears inside `s` as one unbroken piece. A binary spelling has no leading zeros, so 5 is spelled `101`.

<figure data-figure="question"></figure>

Return `true` if every number from 1 to `n` is spelled inside `s`, and `false` if any is missing. Two spellings may share characters of `s`.

## Constraints

- `1 <= s.length <= 1000`
- Every character of `s` is `0` or `1`.
- `1 <= n <= 10^9`
