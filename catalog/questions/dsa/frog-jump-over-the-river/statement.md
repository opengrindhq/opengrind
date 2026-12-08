Given an array `leaves` of `N` integers and an integer `target`. `leaves[K]` is the position that a leaf lands on at second `K`, counting from second 0.

Find the earliest second by which every position from 1 through `target` has had a leaf land on it. Return -1 if some position from 1 through `target` never gets a leaf.

## Constraints

- `1 <= N <= 100000`, where `N` is the length of `leaves`
- `1 <= target <= 100000`
- `1 <= leaves[K] <= 100000`
