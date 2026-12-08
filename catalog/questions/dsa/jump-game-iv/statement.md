You have an array `arr` and start at index 0. You want to reach the last index in as few jumps as possible. From index `i`, one jump can go to any of these:

- index `i + 1`, if it exists;
- index `i - 1`, if it exists;
- any index `j` other than `i` where `arr[j]` equals `arr[i]`.

Return the fewest jumps needed to reach the last index.

## Constraints

- `1 <= arr.length <= 5 * 10^4`
- `-10^8 <= arr[i] <= 10^8`
