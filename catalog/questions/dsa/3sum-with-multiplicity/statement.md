You get an array `arr` of integers and an integer `target`. Count the index triples `i < j < k` whose values add up to the target: `arr[i] + arr[j] + arr[k] == target`.

<figure data-figure="question"></figure>

Values can repeat. Two triples are different when their indices differ, even if their values are the same.

The count can be very large, so return its remainder after dividing by 1000000007 (that is, 10^9 + 7). If no triple adds up to the target, return 0.

## Constraints

- `3 <= arr.length <= 3000`
- `0 <= arr[i] <= 100`
- `0 <= target <= 300`
