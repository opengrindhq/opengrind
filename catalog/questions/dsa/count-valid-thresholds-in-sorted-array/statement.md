You are given a list of N distinct integers, and two integers A and B with A + B = N. The function receives the list as complexities (the N values), and A and B as a and b.

Count the integers X such that exactly A values in the list are greater than or equal to X, and exactly B values are less than X.

Return that count.

## Constraints

- `2 <= N <= 10^5`
- `1 <= A, B <= N`
- `A + B = N`
- `1 <= each value <= 10^9`
- The values are pairwise distinct.
