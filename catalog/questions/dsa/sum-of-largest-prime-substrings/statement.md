You are given a string `s` made only of the digits 0 to 9.

A substring is a run of one or more neighbouring digits of `s`. Read each substring as a whole number. Zeros in front don't change its value, so `02` reads as 2.

Find the values that are prime. A prime is a whole number greater than 1 that only 1 and itself divide. Count each value once, even if several substrings read as it.

<figure data-figure="question"></figure>

Return the sum of the three largest prime values. If there are fewer than three, return the sum of all of them. If there are none, return 0.

## Constraints

- `1 <= len(s) <= 10`
- `s` contains only the digits `0` to `9`
