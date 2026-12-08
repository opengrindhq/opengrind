An n-bit Gray code is a list of 2^n numbers that follows these rules:

- every number is between 0 and 2^n - 1
- the first number is 0
- no number appears twice
- each pair of neighbours in the list differs in exactly one bit
- the last number also differs from the first in exactly one bit

Given `n`, return one such list. Any valid list is accepted.

## Constraints

- `1 <= n <= 16`
