You are given a list of `N` strings. Choose a string `S` of exactly `N` lowercase English letters. `S` doesn't have to come from the list.

Each string that starts with `S` has that prefix deleted, once. Every other string stays as it is, and so does any string shorter than `N`.

<figure data-figure="question"></figure>

The cost is the total length of what remains. Return the `S` that gives the smallest cost. If several do, return the lexicographically smallest one, the first in alphabetical order.

The same string may appear more than once.

## Constraints

- `1 <= N <= 500`, where `N` is the number of strings
- `1 <= length of each string <= 500`
- Every string uses only lowercase English letters.
