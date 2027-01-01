You are given a list of integers `arr` and a count `K`. Run `K` rounds on the list, one after another.

In a round, find the largest value in the list right now and call it `MX`. Then replace every value `x` with `MX - x`. All values in the round use the same `MX`. The next round starts from the new list.

<figure data-figure="question"></figure>

Return the list after `K` rounds, with every value in its original position. When `K` is 0, no round runs, so return the list as it was.

Values can repeat and can be negative.

## Constraints

- `1 <= N <= 10^4`, where `N` is the length of `arr`
- `-10^9 <= arr[i] <= 10^9`
- `0 <= K <= 10^9`
