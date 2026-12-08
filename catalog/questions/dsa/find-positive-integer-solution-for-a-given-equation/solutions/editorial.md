## Try every pair

Call the function on every pair with `x` and `y` from 1 to 1000 and keep the pairs that give `z`. This is correct, and it's simple. But it makes a million calls for every test: O(N²) calls with N = 1000.

## Binary search each x

For a fixed `x`, the value grows with `y`. So for each `x`, a binary search over `y` finds the one `y` that gives `z`, if there is one. Each search takes about ten calls, so the total is O(N log N) calls with N = 1000.

## Walk a staircase from the corner

Start at `x = 1` and `y = 1000`, the top-left corner of the grid of pairs. Look at the value there.

- If it is too small, every pair with this `x` and a smaller `y` is smaller still. So this `x` is finished: move `x` up.
- If it is too big, every pair with this `y` and a bigger `x` is bigger still. So this `y` is finished: move `y` down.
- On a match, record the pair and move both, since no other pair in this row or column can match.

For example 1 (the formula `x*x + y`, `z = 10`), the walk starts at `(1, 1000)`, far too big, and drops `y` until it reaches `(1, 9)`, which matches. It records that pair and moves to `(2, 8)`. It drops `y` to 6 for a second match, then to 1 for the third. Each step removes a whole row or column, so the walk makes at most 2000 calls: O(N) with N = 1000.

The brute force still finishes at these limits, but it asks about five hundred times more pairs than the walk needs.
