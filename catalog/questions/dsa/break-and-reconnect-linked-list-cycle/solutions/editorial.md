## Sort the values, then take the next one up

The story is about a loop, but cutting a link and adding one are easy. The hard part is choosing the node to link to. We want the smallest value that is greater than the start value, and the values come in no order.

So put them in order. Sort a copy of the values and walk it from the smallest. Skip every value up to and including the start value. The first one above it is the value we want. Then find that value in the list, because the question asks for a position.

The picture below runs this on the first example. Watch the sorted copy: the walk stops at the first value above 2.

<figure data-figure="next-up"></figure>

This is correct, because everything after that value is larger still. If the walk reaches the end without finding one, `best` is still `-1`, which is the right answer.

Sorting takes O(n log n) time, and the copy takes O(n) space. That puts every value in order, yet we use only one of them.

## One pass for the smallest value above the start

We don't need the whole order. We need one value: the closest one above the start value.

Picture a gap that runs from the start value up to the best value found so far. A new value can beat the best only if it falls inside that gap. When one does, it becomes the best, and the gap shrinks.

So one walk over the nodes is enough. `ref` holds the start value, and `best` holds the position of the best node so far. It starts at `-1`, for "none yet".

The picture below shows the gap as a blue band over the columns. Watch what 9 and 4 do: 9 rises past the band and is crossed out, while 4 lands inside it.

<figure data-figure="shrinking-gap"></figure>

### Why it is correct

After each node, `best` is the smallest value above the start among the nodes seen. A value at or below the start can never be the target. A value above the best can't be the smallest. So nothing we cross out could have been the answer.

If nothing is above the start value, `best` never changes. On `values = [5, 3, 8, 1]` with `entry = 2`, the start value is 8, and the answer is `-1`.

### Where near-misses break

The target can be any node, not only one on the loop. The picture below runs a version that begins its search where the loop starts. It returns 4 where the answer is 0.

<figure data-figure="skipped-head"></figure>

Two nodes matter here, and they are easy to mix up. The last node is where the new link leaves from. The node at `entry` gives the value to compare with. On `values = [4, 12, 9, 6, 15, 3, 11]` with `entry = 2`, comparing with the last value, 11, returns 1. The answer is 6, the last node itself.

Check `best == -1` before reading `values[best]`. In Python, `values[-1]` is the last value, so a missing check compares with the wrong node and gives no error.

### Cost

Each node is looked at once, with constant work, so this is O(n) time. Only `ref` and `best` are stored, so it is O(1) space. No method can look at fewer nodes: any one it skips might hold the answer.
