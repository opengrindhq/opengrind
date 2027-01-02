A building has floors numbered from `bottom` to `top`, both included. Some of those floors are special. The list `special` names them, in no particular order. All other floors are plain.

Find the longest run of consecutive plain floors. Return how many floors it has, or 0 if every floor is special.

<figure data-figure="question"></figure>

## Constraints

- `1 <= special.length <= 10^5`
- `1 <= bottom <= special[i] <= top <= 10^9`
- Every value in `special` is different.
