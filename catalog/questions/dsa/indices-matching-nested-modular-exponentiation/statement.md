You get a list `variables`. Each entry `[a, b, c, m]` describes one value, worked out in two steps:

1. Raise `a` to the power `b`, then take the remainder after dividing by 10.
2. Raise that remainder to the power `c`, then take the remainder after dividing by `m`.

The result of step 2 is the value of the entry. An index `i` is good when the value of entry `i` equals `target`.

Return the indices of all good entries, in any order. If no index is good, return an empty list. Indices start at 0.

## Constraints

- `1 <= variables.length <= 100`
- `variables[i].length == 4`
- `1 <= a, b, c, m <= 1000`
- `0 <= target <= 1000`
