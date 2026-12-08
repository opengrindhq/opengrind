You are given a list of test cases, each one a lowercase string. The length of a string is its N.

For each string, count how many different letters it contains. The string is good if that count and the string's length are both even or both odd. In other words, they must have the same parity.

Return one value per string, in the same order: 1 if the string is good, otherwise 0.

## Constraints

- `1 <= len(strings) <= 10`
- `1 <= len(strings[i]) <= 10^5`
- The total length of all strings is at most `10^5`.
- Each string uses only the letters `a` to `z`.
