A pronic number is the product of two consecutive integers, `N × (N + 1)`. For example, 12 is pronic because it is 3 × 4.

You are given a string `s` made only of digits. A substring is a run of one or more neighbouring digits of `s`. Read each substring as an integer. Zeros in front don't change its value, so `056` reads as 56.

Two rules limit which substrings count:

- It has at most 9 digits.
- Its value is not 0.

<figure data-figure="question"></figure>

Return true if at least one substring that counts is a pronic number. Otherwise, return false.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only the digits `0` to `9`
