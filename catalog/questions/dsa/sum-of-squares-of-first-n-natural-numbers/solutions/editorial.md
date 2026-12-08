## Add each square by counting

The direct method adds the squares one at a time: 1 squared, 2 squared, and so on up to n squared. The nested-count version in our solutions adds `i` to the total `i` times for each `i`. That gives the same sum, but it takes about n squared steps: O(n^2) time and O(1) space. It is correct, yet for n = 500000 it does far too much work.

## Use the closed form

The sum of the first n squares has a fixed expression: multiply n, n + 1 and 2n + 1, then divide by 6. The product is always divisible by 6, so the division is exact. This takes O(1) time and O(1) space.

Two details matter. Multiply before dividing, so no fraction is lost. And for n = 500000 the product is about 2.5 times 10^17, so use a 64-bit type.

Walk through n = 7. The running totals after each square are 1, 5, 14, 30, 55, 91 and 140. The formula gives 7 times 8 times 15 = 840, and 840 divided by 6 is 140, the same as the last running total.
