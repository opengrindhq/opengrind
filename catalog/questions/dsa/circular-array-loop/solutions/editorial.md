## Walk from every index

Every index has one jump out, so from any index there is only one route to follow. If you keep jumping, you must come back to some index in the end. The hard part is that most routes don't lead to a loop that counts, and you can't tell which index is on one.

So try them all. Start at an index and follow the jumps. Stop when an index jumps the other way, or when an index jumps onto itself. If the walk comes back to its start, it has found a loop.

There is one more way to end. A walk can run into a loop that its start isn't part of, and then it would go round forever. A loop has at most `n` indices, so after `n` steps the walk gives up.

The picture below runs this on the fourth example. Watch index 3: the walks from 0, 1 and 2 all travel down to it and stop there.

<figure data-figure="every-start"></figure>

This is correct, because every loop is tried from one of its own indices. But the same dead end is walked again and again. With `n` starts and up to `n` steps each, that is O(n²) time. It needs O(1) space.

## Label each index with the walk that reached it

When a walk ends without a loop, every index it passed is settled. Each has only one route out, and that route has just been followed to its end. No later walk needs to go through them again.

So leave a label on each index: the start of the walk that reached it first. A walk stops as soon as it meets a label:

- **An earlier walk's label** means a dead end, already explored.
- **Its own label** means the walk left this index and came back. That is a loop.

A walk still stops when an index jumps the other way or onto itself. In the picture below, watch the label row fill once, with no cell ever written twice.

<figure data-figure="label-walks"></figure>

The last walk begins at index 4 and meets its own label at index 5, not at its start. So it finds the loop even though 4 is only the way in. The first approach needed another walk for that.

### Why it's correct

A walk only labels indices that jump its way, and it stops at an index that jumps onto itself. So when it meets its own label, the loop has one direction and more than one index.

Nothing is missed either. Take any loop that counts, and the first walk to reach one of its indices going the loop's way. Nothing on the loop is labelled yet, and nothing on it stops the walk. So it goes all the way round and meets its own label.

When a walk stops because the direction changes, it must not label that index. The walk never followed the jump out of it, so it isn't settled. The index may be on a loop that runs the other way.

### Trap: checking the direction once

The direction has to be checked at every index, not only at the start. The picture below runs a version that forgets this, on `[1, -1, 2]`.

<figure data-figure="mixed"></figure>

A second trap is the wrap. In C++, Java and JavaScript, `%` of a negative number can be negative. Add `n` and take `%` again, or use `Math.floorMod` in Java.

### Cost

Each index is labelled at most once, and each walk ends with at most one more look. That is O(n) time. The labels take O(n) space.
