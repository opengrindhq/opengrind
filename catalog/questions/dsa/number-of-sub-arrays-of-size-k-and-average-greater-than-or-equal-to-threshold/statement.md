You are given a list of integers `arr`, and two integers `k` and `threshold`. A run is exactly `k` numbers that sit next to each other in `arr`.

Return how many runs have an average of at least `threshold`.

<figure data-figure="question"></figure>

A run's average is its sum divided by `k`, and it can be a fraction. An average equal to `threshold` counts. Runs may overlap, and runs that hold the same numbers at different positions count separately.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^4`
- `1 <= k <= arr.length`
- `0 <= threshold <= 10^4`
