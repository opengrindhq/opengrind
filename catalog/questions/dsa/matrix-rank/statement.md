You are given a matrix of integers with `N` rows and `M` columns. Return its rank.

The rank is the size of the largest set of rows where no row can be built from the others. Building a row means multiplying other rows by any numbers, fractions included, and adding the results up entry by entry. Such rows are called linearly independent.

<figure data-figure="question"></figure>

A row of all zeros never counts, because multiplying any row by zero gives it. So a matrix of all zeros has rank 0.

Counting columns in the same way always gives the same number.

## Constraints

- `1 <= N, M <= 500`
- `-10^4 <= matrix[i][j] <= 10^4`
