You are given an array of integers, `arr`. You start on some index and move forward by jumping. Your jumps alternate between two kinds: the 1st, 3rd, 5th... jump is an odd jump, and the 2nd, 4th, 6th... jump is an even jump. Count the jumps, not the indices.

From index `i`, a jump goes to a later index `j` (so `j > i`):

- An odd jump goes to the index whose value is the smallest one that is at least `arr[i]`.
- An even jump goes to the index whose value is the largest one that is at most `arr[i]`.

If several later indices hold that same value, the jump goes to the smallest of those indices. Sometimes no jump is possible from an index.

A starting index is good if you can reach the last index from it by making some number of jumps. The last index is good on its own, with no jumps. Return how many starting indices are good.

## Constraints

- `1 <= arr.length <= 2 * 10^4`
- `0 <= arr[i] < 10^5`
