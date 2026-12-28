You are given `arr`, a list of `N` distinct item weights, and two knapsacks. The first can hold a total weight of `w1`, and the second can hold `w2`.

Each item goes whole into the first knapsack, whole into the second, or into neither. Neither knapsack may hold more than its capacity.

Return the largest total weight you can pack into the two knapsacks together, or 0 if no item fits.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 100`
- `1 <= arr[i] <= 100`
- The values in `arr` are distinct.
- `0 <= w1 <= 100`
- `0 <= w2 <= 100`
