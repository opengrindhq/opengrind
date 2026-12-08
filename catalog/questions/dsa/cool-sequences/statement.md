Given an integer `n`, build a list of `n` distinct integers, each between 1 and 60000 inclusive.

The list is cool when both of these hold:
- The gcd of all its elements is 1.
- Let `M` be the sum of the elements. For every element `a`, the gcd of `a` and `M` is not 1.

Return any cool list, in any order. If no cool list of length `n` exists, return `[-1]`.

## Constraints

- `1 <= n <= 40000`
- Each element is between 1 and 60000, inclusive, and all elements are distinct.
