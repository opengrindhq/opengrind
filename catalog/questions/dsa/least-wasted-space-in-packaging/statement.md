You have `n` packages, and package `i` has size `packages[i]`. Each package goes in a box of its own. A box holds a package when the box is at least as large as the package. The wasted space is the box size minus the package size.

There are `m` suppliers. Supplier `j` sells boxes of the sizes in `boxes[j]`, and you can buy as many of each size as you like. All your boxes must come from one supplier.

<figure data-figure="question"></figure>

Choose the supplier and the boxes that waste the least space in total, added up over all packages. Return that total modulo `10^9 + 7`. If no supplier has a box for every package, return `-1`.

The least total is the smallest one before the modulo is taken. Packages and box sizes can come in any order, and package sizes can repeat.

## Constraints

- `n == packages.length`
- `m == boxes.length`
- `1 <= n <= 10^5`
- `1 <= m <= 10^5`
- `1 <= packages[i] <= 10^5`
- `1 <= boxes[j].length`
- `sum(boxes[j].length) <= 10^5`
- `1 <= boxes[j][k] <= 10^5`
- Within one supplier, every box size is different.
