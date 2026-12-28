## Try every start

You can delete `k` numbers, but you don't know which value to keep or where its best stretch is.

Pick a start, and keep the number that stands there. Walk right and count the numbers that differ. Those are the ones to delete. When there are more than `k`, stop. The numbers kept are the stretch's length minus the deletions.

The picture below runs this on the last example, `[5, 7, 5, 7, 7, 7, 5, 5]` with `k = 1`. The grid has a cell for every stretch: its row is the start, its column the end. Watch each row stop at its red cell. The deletions never go down as a stretch grows, so every longer one from that start fails too.

<figure data-figure="every-start"></figure>

It is correct, because the best stretch starts somewhere and every start is tried. But a walk can run to the end of the list. With 100,000 equal numbers, that is about 5 billion steps. The time is O(n²) and the space is O(1).

The waste is easy to see. Start 1 walks over the 7s at 1, 3, 4 and 5. Starts 3, 4 and 5 then walk over the same 7s again.

## A window over each value's positions

Fix the value to keep, say 7. A useful stretch starts and ends on a 7, because any other number at an end only costs a deletion. So we only need the indexes where 7 stands.

Those indexes also give the deletions. A stretch from one 7 to another has a length, and we know how many 7s it holds. Everything else in it must go:

`deleted = length − kept`

The picture below counts it for all the 7s in the example.

<figure data-figure="one-value"></figure>

So store the indexes of each value in a list, `spots`. Then move a window over that list. `right` takes the next index. While the stretch from `spots[left]` to `spots[right]` needs more than `k` deletions, move `left` forward. Then `right - left + 1` is the number kept. This is a sliding window, run once for each value.

Step through it below. The list on top shows the stretch, and `spots` shows the window. Dotted cells of the grid are never tested, because their ends differ. Watch the 5s: when the stretch from 0 to 6 fails, `left` moves twice before the window fits again.

<figure data-figure="windows"></figure>

Ten tests settle the whole grid. The answer, 4, comes from the second value, so every value needs its turn.

### Why nothing is missed

`left` only leaves a start when the stretch from it needs more than `k` deletions. A later `right` makes that stretch longer, so it needs at least as many. That start can never fit again.

When a window fits, it has the earliest start that can still work. Any later start with the same end keeps fewer. So for every end, the window holds the most that can be kept.

### The traps

The window's length in `nums` is not the answer. Deleted numbers leave the list, so only the kept ones count. On `[1, 2, 3, 1]` with `k = 2`, a window can cover all four numbers. After deleting the 2 and the 3, two 1s are left. The answer is 2.

A stretch that needs exactly `k` deletions fits. On `[1, 2, 1, 2, 1]` with `k = 2`, all three 1s can stay. Stopping at `deleted >= k` gives 2.

### The cost

Each index goes into one list. `right` visits it once, and `left` passes it at most once. So all the windows together take O(n) time. The lists hold `n` indexes, so the space is O(n).
