## String conversion

The simplest approach computes the element total with a sum of the array, then converts each integer into a string to inspect its decimal characters. Each character is converted back to an integer and accumulated into the digit total.

For an array of `n` numbers where each number has at most `d` digits (here at most 4 digits since values are up to 2000), string conversion requires O(n · d) time and allocates temporary strings taking O(d) auxiliary space.

## Arithmetic digit extraction

We can avoid string allocations entirely by extracting digits using arithmetic operations. In a single pass over the array:

1. Add each number `x` to the running element sum.
2. In an inner loop, repeatedly take `x % 10` to get the lowest digit, add it to the running digit sum, and update `x` to `x // 10` until `x` becomes 0.
3. Compute the absolute difference between the two totals.

Walkthrough on `nums = [2, 18, 5, 23]`:

- Element sum: `2 + 18 + 5 + 23 = 48`.
- Decomposing each number into base-10 digits:
  - `2`: digit `2`.
  - `18`: `18 % 10 = 8`, `1 % 10 = 1`. Digits sum to `1 + 8 = 9`.
  - `5`: digit `5`.
  - `23`: `23 % 10 = 3`, `2 % 10 = 2`. Digits sum to `2 + 3 = 5`.
- Digit sum: `2 + 9 + 5 + 5 = 21`.
- Absolute difference: `|48 - 21| = 27`.

Because all elements are positive, each number is at least as large as its digit sum (`x >= sum of digits` with equality if and only if `x < 10`). Hence, the element total is always greater than or equal to the digit total.

Time complexity is O(n · d), which is O(n) since `d <= 4`. Auxiliary space is O(1).
