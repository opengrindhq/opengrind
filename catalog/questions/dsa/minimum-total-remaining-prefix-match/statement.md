You are given `N` lowercase strings, where `N` is how many strings there are. Choose a string `S` of length exactly `N`, made only of lowercase English letters. For every string that starts with `S`, delete that prefix. Strings that do not start with `S` stay as they are.

The cost is the total length of the strings that remain after these deletions. Choose `S` so the cost is as small as possible. If several choices give the smallest cost, return the lexicographically smallest `S`.

A string shorter than `N` never starts with `S`, so it never loses anything.

## Constraints

- `1 <= N <= 500`, where `N` is the number of strings
- `1 <= length of each string <= 500`
- Every string uses only lowercase English letters.
