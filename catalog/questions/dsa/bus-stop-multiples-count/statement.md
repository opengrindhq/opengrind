A row of `N` bus stops is numbered 1 to `N`. Stop `i` has `stops[i - 1]` buses that can be boarded there.

A bus starts at some stop `j`. It stops at every stop whose number is a multiple of `j`, including stop `j` itself.

Find how many buses start at each stop from 1 to `N`, and return those counts in stop order.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of `stops`
- `0 <= stops[i] <= 10^9`
- The input is consistent: every answer count is zero or more.
