You are given two integers, `num` and `k`. Choose a set of positive integers that follows two rules:

- Every number in the set ends in the digit `k`.
- The numbers in the set add up to exactly `num`.

The set may hold the same number more than once. Return how many numbers the smallest such set has, or `-1` if there is no such set.

<figure data-figure="question"></figure>

The empty set adds up to 0, so when `num` is 0 the answer is 0. Zero is not a positive integer, so the smallest number that ends in 0 is 10.

## Constraints

- `0 <= num <= 3000`
- `0 <= k <= 9`
