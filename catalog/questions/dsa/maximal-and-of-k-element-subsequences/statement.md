You are given a list of `N` integers and a length `K`. Choose `K` of the integers by position, and take the bitwise AND of the chosen values. Two choices are different when they use different positions, even if the values match.

Find the largest AND that any such choice can give, and how many choices reach it. Return a list of two integers: the largest AND first, then the count modulo 1000000007.

## Constraints

- `1 <= K <= N <= 100000`
- `0 <= each value <= 10^9`
