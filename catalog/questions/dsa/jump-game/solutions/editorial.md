## Try every jump from every place reached

Start a list of places to visit with the first position. Take a place off the list and try every jump from it. Each place you reach that is new goes on the list. Stop as soon as the last position is reached.

It is correct, because every reachable place gets visited. But the same places are checked again and again, once for each jump that reaches them. The picture walks the first example, one place at a time. Watch the set of places seen grow while the list to visit shrinks.

<figure data-figure="places"></figure>

Each place is taken off once, but it tries every jump it allows. So the work is O(n²) time in the worst case, and O(n) space for the places seen. At 10,000 positions that is up to about 50 million steps.

## Keep the furthest place reachable so far

The brute force keeps re-checking places. A single number can say how far the walk has got, so it does not need the list. Keep `reach`, the farthest index you can get to so far, starting at 0.

Walk forward once. At each index, first check that the index is not past `reach`. If it is, you cannot stand there, so the answer is no. Otherwise, standing there reaches up to the index plus its value, so raise `reach` to that. As soon as `reach` covers the last index, the answer is yes.

The picture walks the second example, one position at a time. Watch the bracket: it grows only when a place raises the reach. The cross marks the place the walk never reaches.

<figure data-figure="reach"></figure>

A zero blocks only the place it sits on. A jump from earlier can pass over it, so the walk keeps going. A place past the reach must not raise it, or the list `1, 0, 0, 5, 5` would wrongly say yes.

Each index is visited once, so the time is O(n), and only `reach` and the index are kept, so the space is O(1).
