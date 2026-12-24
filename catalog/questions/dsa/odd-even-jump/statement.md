You are given an array of integers `arr`. The same value can appear more than once.

You pick a starting index and move forward by jumping. The 1st, 3rd, 5th... jumps you make are odd jumps. The 2nd, 4th, 6th... are even jumps. It is the count of jumps that matters, not the index you are on.

From index `i`, each jump goes to a later index `j`, so `j > i`:

- An odd jump goes to the smallest value that is at least `arr[i]`.
- An even jump goes to the largest value that is at most `arr[i]`.

If several later indices hold that value, the jump goes to the smallest of those indices. If no later value fits, the jump can't be made.

<figure data-figure="question"></figure>

A starting index is good if you can reach the last index from it. The last index is itself good, with no jumps. Return how many starting indices are good.

## Constraints

- `1 <= arr.length <= 2 * 10^4`
- `0 <= arr[i] < 10^5`
