## Add up the climbs

Think of each position as a bar that must be built up from zero. An operation adds one to a range, so it can serve several bars at once. Walk the target from left to right, keeping the height of the bar before. When a bar is taller than the one before it, the extra height is new work that no earlier operation can cover, so add the difference. When a bar is shorter, the operation that built the taller bar can simply stop before it, so the drop costs nothing.

It is correct because each operation can open at most one new climb, and the climbs add up exactly to the work needed. Opening one operation per unit of climb, each running until the target first drops below it, reaches the target with that many operations, and no fewer can do it.

Time: `O(n)`. Space: `O(1)`.

On Example 1, `target = [2, 2, 5, 1]`:

| Position | Value | Previous | Climb added | Total |
|---|---|---|---|---|
| 0 | 2 | 0 | 2 | 2 |
| 1 | 2 | 2 | 0 | 2 |
| 2 | 5 | 2 | 3 | 5 |
| 3 | 1 | 5 | 0 | 5 |

The answer is 5: one operation covers all four positions, one covers the first three, and three more cover only the third position.
