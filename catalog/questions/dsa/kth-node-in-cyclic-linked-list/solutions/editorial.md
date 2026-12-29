## Take every step

Following one link is easy. The trouble is that `steps` can be a billion, and the list never ends.

Start with the plain walk. The nodes are numbered in order, so node `i` leads to node `i + 1`. Only the last node is different: it leads back to node `cycle_start`. Keep the number of the node you are on, and move it `steps` times.

The picture below walks the last example, 9 steps on a list of five nodes. The bottom row lays the walk out flat, one box for each step. Watch its values: once the walk is in the loop, 4, 7, 2 keep coming back.

<figure data-figure="walk"></figure>

This is correct, but it takes O(steps) time. A billion steps is far too slow, even on a list of two nodes. The space is O(1), one node number.

## Cut off one lap at a time

Going once round the loop is a lap. **A whole lap ends on the node it started from, so a walk with one lap less stops on the same node.**

The loop runs from node `cycle_start` to the last node, so a lap takes `N - cycle_start` steps. While the walk has `N` steps or more, it has gone round the loop, and we can take one lap off. Once fewer than `N` steps are left, the walk never uses the link back. Then the number of steps is the number of the node.

The picture below does this on the same walk. Watch where the shorter walk ends: every cut lands on another 7.

<figure data-figure="one-lap-less"></figure>

Two cuts replace six of the nine steps. But in a small loop each cut saves only a few steps. A billion steps round two nodes still needs about 500 million cuts. The time is O(steps / loop length), with O(1) space.

## Count the steps, then wrap into the loop

Taking off laps until less than one is left is what a remainder does. So one division makes every cut at once.

If `steps` is less than `N`, the answer is node `steps`, as before. Otherwise four small sums find the node:

- The loop has `N - cycle_start` nodes.
- The first `cycle_start` steps only lead to the loop. The other `steps - cycle_start` go round it.
- Divide those by the length of the loop. The remainder, written `%`, is what the whole laps leave over.
- Count that many nodes on from `cycle_start`.

The picture below lays the same walk's steps in rows, one lap to a row. Watch the full rows go, and what is left in the last one.

<figure data-figure="lap-rows"></figure>

### Why it's correct

The nodes in the loop come round in a fixed order. So two steps that are a whole number of laps apart land on the same node. The remainder is always less than a lap, so counting on from `cycle_start` never runs past the last node.

The laps start at `cycle_start`, not at the head. Treating the whole list as one circle gives `values[steps % N]`. On `values = [7, 3, 9, 4]` with `cycle_start = 1` and `steps = 4`, that returns 7. The real walk goes back to node 1 and stops on 3.

The first check matters too. When the walk ends before the loop, `steps - cycle_start` is negative, and there is no lap to take out. On `values = [10, 20, 30, 40, 50]` with `cycle_start = 3` and `steps = 2`, Python's `%` turns −1 into 1 and returns 50. The answer is 30.

### Cost

There are a few sums and one lookup, whatever the number of steps. That is O(1) time and O(1) space.
