A bank's floor plan is a grid of rows and columns. The plan is given as a list of strings, one per row. A `'1'` marks a cell with a security device, and a `'0'` marks an empty cell.

A laser beam joins two devices when both of these hold:

- The two devices sit in different rows, `r1` and `r2`, with `r1 < r2`.
- No row strictly between `r1` and `r2` contains a device.

Beams are independent. Each beam is counted on its own, even when two beams share a device.

Find how many laser beams the bank contains, and return that count.

## Constraints

- `m == bank.length`
- `n == bank[i].length`
- `1 <= m, n <= 500`
- `bank[i][j]` is `'0'` or `'1'`.
