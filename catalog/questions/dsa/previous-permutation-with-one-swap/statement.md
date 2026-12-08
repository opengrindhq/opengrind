You have a list `arr` of whole numbers, each at least 1. Numbers may repeat.

A move swaps the numbers at two positions. Using exactly one move, you want the arrangement that comes just before `arr` in dictionary order: the largest list you can reach that is still smaller than `arr`, compared element by element from the front.

Return that list. If no single swap makes the list smaller, return `arr` unchanged.

## Constraints

- `1 <= arr.length <= 10^4`
- `1 <= arr[i] <= 10^4`
