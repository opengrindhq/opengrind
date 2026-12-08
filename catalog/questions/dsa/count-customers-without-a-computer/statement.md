You are given an array `arr` in which every value appears exactly twice. The first position of a value is its arrival, and the second position is its departure. Events happen in array order.

There are `k` computers, all free at the start. When a value arrives, it takes a free computer if one exists. If every computer is busy, the value leaves at once without using one. When a value departs, it frees its computer only if it took one earlier.

Return how many values arrive to find every computer busy and leave at once.

## Constraints

- `2 <= arr.length <= 200000`, and every value occurs exactly twice
- `1 <= arr[i] <= 100000`
- `1 <= k <= 100000`
