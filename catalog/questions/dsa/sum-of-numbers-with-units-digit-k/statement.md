You are given two integers, `num` and `k`. Build a multiset of positive integers, which may repeat a value, under these rules:

- The last digit of every number in the set is `k`.
- The numbers in the set add up to `num`.

Return how many numbers the smallest valid set has. If every attempt fails, return `-1`. An empty set adds up to 0, so when `num` is 0 the answer is 0.

A positive integer that ends in 0 is at least 10, so 10 is the smallest such number.

## Constraints

- `0 <= num <= 3000`
- `0 <= k <= 9`
