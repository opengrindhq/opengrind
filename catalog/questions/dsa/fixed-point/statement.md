You are given `arr`, a list of integers in strictly increasing order. Positions are counted from 0.

A position matches when the number stored there equals the position itself. Return the smallest position that matches. If none does, return `-1`.

<figure data-figure="question"></figure>

Checking every position is correct. Can you find the answer without looking at them all?

## Constraints

- `1 <= arr.length < 10^4`
- `-10^9 <= arr[i] <= 10^9`
- `arr[i] < arr[i + 1]` for every valid `i`
