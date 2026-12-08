Given a string `s` made only of digits, decide whether some substring of `s` is a pronic number.

A pronic number is a product of two consecutive integers: its value equals `N * (N + 1)` for some integer `N`. Each substring counts by the integer its digits spell, so `05` has value 5 and `056` has value 56. A substring whose value is 0 does not count, and only substrings of at most 9 digits are checked.

Return true if at least one substring counts, and false otherwise.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only the digits 0 to 9
