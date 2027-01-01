You are given a polynomial as two arrays of the same length. Term `i` has the coefficient `coefficients[i]` and the degree `degrees[i]`, which is its power of x. For example, coefficient 5 and degree 3 mean 5x³. The terms can come in any order, and a degree can repeat.

Add together the terms that share a degree. Drop any degree whose total is zero.

Return what is left as a list of `[coefficient, degree]` pairs, from the highest degree to the lowest. If nothing is left, return an empty list.

<figure data-figure="question"></figure>

## Constraints

- `len(coefficients) == len(degrees)`
- `1 <= len(coefficients) <= 10^5`
- `-10^5 <= coefficients[i] <= 10^5`
- `0 <= degrees[i] <= 10^5`
- A total can reach 10^10 in size, so use 64-bit integers.
