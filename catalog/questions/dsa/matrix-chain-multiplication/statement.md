A chain of matrices is described by a list of sizes. The list `dims` has `len(dims)` numbers. Matrix `i`, counting from 0, has `dims[i]` rows and `dims[i + 1]` columns, so each matrix fits the next one.

Multiplying a `p x q` matrix by a `q x r` matrix takes `p * q * r` scalar multiplications. The chain can be grouped in many ways, depending on where the parentheses go, and the grouping changes the total cost. Return the fewest scalar multiplications needed to multiply the whole chain. A chain of one matrix needs none.

## Constraints

- `2 <= len(dims) <= 100`
- `1 <= dims[i] <= 100`
