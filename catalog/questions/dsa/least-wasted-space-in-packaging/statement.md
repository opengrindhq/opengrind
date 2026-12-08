There are `n` packages. Package `i` has size `packages[i]`. Each package goes in its own box, and a box can hold a package only when the box is at least as large as the package. The space left over in a box, the box size minus the package size, is wasted.

There are `m` suppliers. Supplier `j` sells boxes of the sizes listed in `boxes[j]`, and each size comes in unlimited quantity. Choose one supplier and use only its boxes. The total waste is the sum of the wasted space over all packages.

Return the least total waste over all suppliers. A supplier that cannot hold every package is not allowed. If no supplier can hold every package, return -1. Since the answer can be large, return it modulo `10^9 + 7`.

## Constraints

- `n == packages.length`
- `m == boxes.length`
- `1 <= n <= 10^5`
- `1 <= m <= 10^5`
- `1 <= packages[i] <= 10^5`
- `1 <= boxes[j].length` and `sum(boxes[j].length) <= 10^5`
- `1 <= boxes[j][k] <= 10^5`
- Within one supplier, every box size is different.
