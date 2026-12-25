You are given a list of distinct integers `arr` and an integer `k`. The numbers play a game in rounds.

In each round, the two numbers at the front, `arr[0]` and `arr[1]`, meet. The larger one wins and stays at index 0. The smaller one moves to the end of the list, and the numbers after it move up.

<figure data-figure="question"></figure>

The game ends as soon as one number has won `k` rounds in a row. Return that number.

`k` can be much larger than the length of `arr`. The game always has a winner.

## Constraints

- `2 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^6`
- All integers in `arr` are distinct.
- `1 <= k <= 10^9`
