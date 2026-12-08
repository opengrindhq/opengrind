You get a list `start` of `n` integers and an integer `d`. Each `start[i]` gives a range of whole numbers from `start[i]` up to `start[i] + d`, both included.

Pick one whole number from each range, so that you end up with `n` picks and the `i`th pick lies in the `i`th range. The score of your picks is the smallest absolute difference between any two of them. Two picks may be equal, which gives a score of 0.

Return the largest score you can get.

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of `start`
- `0 <= start[i] <= 10^9`
- `0 <= d <= 10^9`
