You are given an array of digits with a fixed length. Every zero in it is copied, so each zero takes up two slots side by side. The other values keep their order and move right to make room. Any value that would sit past the end of the array is dropped.

Change the array itself. Return nothing.

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= arr[i] <= 9`
