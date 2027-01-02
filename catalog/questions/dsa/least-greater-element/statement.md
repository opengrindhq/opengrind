You are given a list of integers `arr`. Build a new list of the same length.

For each position `i`, look only at the values after it. Put the smallest one that is strictly greater than `arr[i]` at position `i` of the new list. An equal value doesn't count. If no later value is greater, put -1.

<figure data-figure="question"></figure>

Return the new list.

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= arr[i] <= 10^9`
