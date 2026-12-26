A printer printed a list of whole numbers but left out the spaces between them. The output is one long string of digits, `s`.

Every number in the list was between 1 and `k`, both included. No number was printed with a leading zero, so 7 is `7`, never `07`.

<figure data-figure="question"></figure>

Return how many different lists could have printed `s`, or 0 if there are none. The answer can be very large, so return it modulo 10^9 + 7.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits 0 to 9, and its first digit is not 0.
- `1 <= k <= 10^9`
