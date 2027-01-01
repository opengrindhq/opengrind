A frog wants to cross a river. It needs a leaf on every position from 1 through `target`.

One leaf lands each second, counting from second 0. You are given an array `leaves` of `N` integers, where `leaves[K]` is the position the leaf lands on at second `K`. Leaves never move once they land.

Find the earliest second by which every position from 1 through `target` has a leaf. Return -1 if some position never gets one.

Several leaves can land on the same position, and a leaf can land past `target`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 100000`, where `N` is the length of `leaves`
- `1 <= target <= 100000`
- `1 <= leaves[K] <= 100000`
