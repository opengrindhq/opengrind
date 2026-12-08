Start with one member in generation 1. That member is the root and has the flag true. Every member has a flag, either true or false. Flag true means male and flag false means female, so the answer is true when the member is male.

A member with flag true has exactly two children: a child with flag true first, then a child with flag false. A member with flag false has exactly two children: a child with flag false first, then a child with flag true.

Generation N has 2^(N - 1) members. Number them 1 to 2^(N - 1) from left to right: the children of an earlier parent come before the children of a later parent, and a parent's first child comes before its second.

Given N and K, return the flag of the member at position K of generation N.

## Constraints

- `1 <= n <= 50`
- `1 <= k <= 2^(n - 1)`
