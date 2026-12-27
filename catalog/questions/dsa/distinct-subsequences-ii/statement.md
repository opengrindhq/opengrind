You are given a string `s`. Delete any of its letters, or none, and keep the rest in their original order. The letters left spell a string.

Count the different strings you can spell this way. Two ways that spell the same string count once. The empty string does not count.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 2000`
- `s` is made of lowercase English letters.
