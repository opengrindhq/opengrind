Write the whole numbers from `1` to `n` in a row, in order. Then keep making passes until one number is left:

- A pass from left to right removes the first number, then every other number after it.
- The next pass runs from right to left, removing the last number, then every other number before it.
- Passes alternate between the two directions, starting from left to right.

Return the number that is left at the end.

## Constraints

- `1 <= n <= 10^9`
