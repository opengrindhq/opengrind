A bank's floor plan is a grid, given as a list of strings, one string per row. A `'1'` is a cell with a security device. A `'0'` is an empty cell.

<figure data-figure="question"></figure>

A laser beam joins two devices when both of these hold:

- The two devices are in different rows.
- No row strictly between those two rows contains a device.

There is one beam for every such pair of devices, so a device can be part of many beams. The columns don't matter.

Return the total number of laser beams in the bank. If no two devices can be joined, return `0`.

## Constraints

- `m == bank.length`
- `n == bank[i].length`
- `1 <= m, n <= 500`
- `bank[i][j]` is `'0'` or `'1'`.
