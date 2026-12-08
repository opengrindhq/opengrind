Given a list of integers called values and a number k, find the shortest contiguous part of the list that holds exactly k different values.

Return the start and end positions of that part as a pair [start, end], counting positions from 0. If several parts are equally short, return the one with the smallest start. If no part holds exactly k different values, return [-1, -1].

## Constraints

- `1 <= values.length <= 200000`
- `1 <= k <= 200000`
- `-100000 <= values[i] <= 100000`
