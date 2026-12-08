You are given two arrays of the same length. The first holds the coefficients of the terms of a polynomial, and the second holds each term's degree. Term `i` is `coefficients[i]` times x raised to the power `degrees[i]`.

Add together the terms that share a degree. Drop any degree whose total is zero. Return what is left as a list of `[coefficient, degree]` pairs, from the highest degree to the lowest, with each degree appearing once. If every term cancels, return an empty list.

## Constraints

- `len(coefficients) == len(degrees)`
- `1 <= len(coefficients) <= 10^5`
- `-10^5 <= coefficients[i] <= 10^5`
- `0 <= degrees[i] <= 10^5`
- A total can reach about 10^10 in size, so use 64-bit integers.
