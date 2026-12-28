You are given `arr`, a list of non-negative integers in any order. Values may repeat. A subset is any choice of positions from the list, including none of them.

The bitwise OR of a subset is the OR of all its values: in binary, it has a 1 in every place where at least one of them has a 1. The empty subset has OR 0.

Find the largest bitwise OR that any subset can reach. Return the size of the smallest subset that reaches it. If every value is 0, the empty subset already does, so return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= arr[i] <= 10^3`
