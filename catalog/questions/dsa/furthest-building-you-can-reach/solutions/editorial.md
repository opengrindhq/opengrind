## Try every ladder count

Walk the row and keep, for each number of ladders used so far, the most bricks you can still have. Call that list `most`. For each step:

- A flat or downhill step costs nothing, so every state carries over.
- A climb can be paid with bricks from any state that has enough, or it can use one more ladder.

When no state survives a step, the furthest building is the one before it. Each step scans up to `L + 1` states, so this is O(n · L) time and O(L) space. It is correct, but with 100,000 buildings and 100,000 ladders it is far too slow.

## Ladders on the biggest climbs so far

A ladder covers a climb of any size, so it is worth most on the biggest one. Walk the row and handle each climb as it comes:

1. Count the climb and put it in a min-heap of climbs covered by ladders.
2. If there are now more climbs than ladders, the smallest one gives up its ladder and is paid for with bricks.
3. If the bricks go below zero, you cannot reach the building at the end of that climb, so the answer is the building where it started.

On the first example, `heights = [1, 5, 1, 2, 9, 3]`, with 4 bricks and 1 ladder:

| Climb | Step | Covered by ladders | Bricks left |
|---|---|---|---|
| 4 | 0 → 1 | [4] | 4 |
| 1 | 2 → 3 | [1, 4], then the 1 moves to bricks | 3 |
| 7 | 3 → 4 | [4, 7], then the 4 moves to bricks | 3 − 4 = −1 |

The bricks go negative on the climb from building 3 to building 4, so the answer is 3.

Each climb is pushed and popped at most once, so the time is O(n log n) and the space is O(n).
