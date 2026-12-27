Let `A` be the string `s1` written `n1` times in a row, with nothing in between.

You may delete any letters of `A`, or none. The letters that remain keep their order.

Call `s2` written `n2` times in a row one group. Return the largest number `m` such that `m` groups, one after another, can be what remains of `A`. If not even one group can be left, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s1.length, s2.length <= 100`
- `s1` and `s2` contain only lowercase English letters.
- `1 <= n1, n2 <= 10^6`
