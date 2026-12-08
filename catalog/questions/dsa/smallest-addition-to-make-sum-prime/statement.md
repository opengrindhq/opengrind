You are given an array `values`. Add up all its elements to get the total.

Find the smallest non-negative whole number that must be added to that total so the result is a prime number. If the total is already prime, the answer is 0. Otherwise, the answer is the gap from the total up to the next prime above it.

A prime is a whole number greater than 1 with no divisors other than 1 and itself. So 0 and 1 are not prime.

Return that number as an integer.

## Constraints

- `1 <= values.length <= 10^5`
- `0 <= values[i] <= 10^4`
