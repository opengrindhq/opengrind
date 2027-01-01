You get a binary string `s`. It is a positive integer `n` written in base 2, with no leading zeros.

One step replaces a number with how many 1s its binary form has. For example, 6 is `110`, so one step turns it into 2.

A positive integer is k-reducible when it reaches 1 in at most `k` steps. The number 1 is already there, so it needs no steps.

Count the k-reducible integers from 1 up to, but not including, `n`. Return the count modulo `10^9 + 7`. When `n` is 1, there are none, so return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 800`
- `s` starts with `1` and holds only the characters `0` and `1`
- `1 <= k <= 5`
