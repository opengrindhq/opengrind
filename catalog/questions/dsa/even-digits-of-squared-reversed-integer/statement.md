You are given an integer `n`. Do these steps in order.

1. Reverse the digits of `n`. Leading zeros in the reversed number are dropped, so 1000 becomes 1.
2. Square the reversed number.
3. Read the square from left to right and keep its even digits: 0, 2, 4, 6 and 8.

Return the kept digits as text, in the order they appear, with one space between each digit and the next. A digit that appears more than once is kept each time. If the square has no even digits, return an empty string.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 10^6`
