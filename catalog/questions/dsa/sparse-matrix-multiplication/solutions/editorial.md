## Triple loop

For each cell of the answer, add up the products of its row in the first matrix and its column in the second. This is correct and simple. It does `m` times `k` times `n` multiplications, which is at most a million here, so it runs well inside the time limit even though most entries are zero. Whether the input is sparse or not, this is fine at these limits.

## Width taken from the first matrix

Build the answer with as many columns as the first matrix has. The answer must have as many columns as the second matrix, so this gives the wrong shape whenever the two widths differ. Wrong.

## Guard on the wrong row

Skip a product when the second matrix's entry in the answer's row and column is zero. The guard should check the entry the product uses, which is in row `x`, not row `i`. Wrong when the two entries differ.

## Walk only the nonzero entries

A product with a zero factor is always zero, so it never has to be formed. Look at each row of the second matrix once and keep only its nonzero entries with their column numbers. Then, for each nonzero entry of the first matrix, add its product into the matching cells of its answer row, visiting only the nonzero entries of the matching row of the second matrix.

Walk through the first example, `[[1, 0, 2], [0, 3, 0]]` times `[[4, 0], [0, 5], [6, 0]]`. The nonzero lists for the second matrix are row 0: column 0 with 4; row 1: column 1 with 5; row 2: column 0 with 6. Row 0 of the first matrix has nonzero entries 1 at index 0 and 2 at index 2. The 1 adds 4 into column 0. The 2 adds 6 into column 0 of the answer, so that cell becomes 4 + 12 = 16. Row 1 has a 3 at index 1, which adds 15 into column 1. The answer is `[[16, 0], [0, 15]]`.

The work is the cost of listing the nonzero entries plus one step for each product actually formed. In the worst case, when every entry is nonzero, this is O(m times k times n), the same as the triple loop, and the answer takes O(m times n) space.
