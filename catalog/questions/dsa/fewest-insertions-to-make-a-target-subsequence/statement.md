You have `target`, a list of distinct integers, and `arr`, a list that may repeat values. In one step you may insert any integer at any spot in `arr`, including the very start and the very end.

Return the fewest steps needed so that `target` is a subsequence of `arr`. A subsequence keeps the order of the list, but its items do not have to sit next to each other. If `target` is already a subsequence of `arr`, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= target.length, arr.length <= 10^5`
- `1 <= target[i], arr[i] <= 10^9`
- `target` has no repeated values
