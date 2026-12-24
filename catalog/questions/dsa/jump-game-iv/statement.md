You are given a list of integers `arr`. You start at index 0 and want to reach the last index. From index `i`, one jump can land on:

- index `i + 1` or index `i - 1`, if it is in the list;
- any other index `j` where `arr[j]` equals `arr[i]`, however far away.

<figure data-figure="question"></figure>

Return the fewest jumps needed to reach the last index. If the list has one element, you are already there, so return `0`.

## Constraints

- `1 <= arr.length <= 5 * 10^4`
- `-10^8 <= arr[i] <= 10^8`
