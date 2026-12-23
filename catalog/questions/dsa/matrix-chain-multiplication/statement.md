You have a chain of matrices to multiply, described by a list of sizes `dims`. Matrix `i`, counting from 0, has `dims[i]` rows and `dims[i + 1]` columns. So `len(dims)` sizes describe `len(dims) - 1` matrices, and each one fits the next.

Multiplying a `p × q` matrix by a `q × r` matrix takes `p × q × r` scalar multiplications, and gives a `p × r` matrix.

The matrices must stay in order, but you choose where the parentheses go. Every grouping gives the same product, but the cost can differ.

Return the fewest scalar multiplications needed to multiply the whole chain. A chain of one matrix needs none.

<figure data-figure="question"></figure>

You are given only the sizes, not the matrices. Sizes can repeat.

## Constraints

- `2 <= len(dims) <= 100`
- `1 <= dims[i] <= 100`
