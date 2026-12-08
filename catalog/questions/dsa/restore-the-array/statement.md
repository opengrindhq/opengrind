A printer was meant to print a list of whole numbers. It forgot to put spaces between them, so the output is one long string of digits, `s`.

Every number in the original list was between 1 and `k`, both included. None of them had a leading zero, so the number 7 is printed as `7`, never as `07`.

Return how many different lists could have produced `s`. The answer can be very large, so return it modulo 10^9 + 7.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits 0 to 9, and its first character is not `0`.
- `1 <= k <= 10^9`
