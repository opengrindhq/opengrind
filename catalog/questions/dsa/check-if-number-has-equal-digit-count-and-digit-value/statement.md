You are given a string `num` made only of digits. Its positions are numbered from 0.

The digit at position `i` claims how many times the digit `i` appears in the whole string. Return `true` if every position's claim is exactly right. Otherwise, return `false`.

In the picture, position 0 holds 2, so the digit 0 should appear exactly twice.

<figure data-figure="question"></figure>

A position that holds 0 claims that its digit never appears. The string may start with 0.

## Constraints

- `1 <= num.length <= 10`
- `num` contains only digits.
