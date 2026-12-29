You get a list `original` of `n` integers and a list `bounds` of `n` pairs, one pair `[low, high]` for each entry.

A **copy** is a list of `n` integers that follows two rules:

- **Same steps.** Going from one entry to the next, the copy changes by exactly as much as `original` does: `copy[i] - copy[i - 1]` equals `original[i] - original[i - 1]` for every `i` from 1 to `n - 1`.
- **Inside the pairs.** Each entry stays within its own pair, both ends allowed: `bounds[i][0] <= copy[i] <= bounds[i][1]` for every `i` from 0 to `n - 1`.

<figure data-figure="question"></figure>

Return how many different copies there are, or 0 if there are none. Two copies are different when any entry differs. `original` itself counts if it stays inside every pair.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of both `original` and `bounds`
- `1 <= original[i] <= 10^9`
- `1 <= bounds[i][0] <= bounds[i][1] <= 10^9`
