`N` bus stops stand in a row, numbered 1 to `N`. Stop `i` has `stops[i - 1]` buses that can be boarded there.

A bus that starts at stop `j` stops at every stop in the row whose number is a multiple of `j`, including stop `j` itself. So one bus can be counted at many stops.

<figure data-figure="question"></figure>

Return a list with the number of buses that start at each stop, from stop 1 to stop `N`.

## Constraints

- `1 <= N <= 10^5`, where `N` is the length of `stops`
- `0 <= stops[i] <= 10^9`
- The input is consistent: every count in the answer is zero or more.
