## Scan the whole list

The target may appear many times, and you don't know where its copies start or stop.

The simplest answer is to look at every position from the front. Note each one that holds the target. The first note and the last note are the answer. With no notes, return `[-1, -1]`.

The picture below scans the first example for 4.

<figure data-figure="scan"></figure>

This is always correct, because no position is skipped. But each look settles only one position, so 100,000 values take 100,000 looks. That is O(n) time, and the question asks for O(log n). The notes take O(n) space when every value is the target.

## Two searches for the edges

Binary search is the usual way to find a value in O(log n). It looks at the middle and drops the half that can't hold the target. But it stops at whichever copy it meets first. In the first example, its first look lands on position 3. That is the last 4, and nothing about that look says so.

Walking outwards from that copy finds both ends. But if every value is the target, the walk visits the whole list. We are back to O(n).

So don't search for a copy. Search for the two edges.

The list is sorted, so all the copies sit in one block. Ask one question of every value: is it at least 4? The answers go from no to yes once, and never back. The picture below colours no orange and yes blue. The first blue cell is the first copy.

The second row asks whether each value is above 4. Its change of colour comes just after the block, so the last orange cell is the last copy.

<figure data-figure="edges"></figure>

Finding one change of colour is a job for halving. Look at the middle value. If it is orange, everything before it is orange too. If it is blue, everything after it is blue too. Either way, one look settles about half the blanks.

Step through both searches below. In each row, watch the blanks shrink until the two colours meet.

<figure data-figure="halve"></figure>

Six looks find both ends. When a look turns out blue, the search still goes left, even if it has just found a 4. That is what separates it from an ordinary binary search.

Finding the first value that is at least `x` is called a lower bound search. For integers, "above 4" means "at least 5". So the second search is the same function, called with `target + 1`.

### Why it's correct

In each search, everything before `lo` is known to be too low. Everything from `hi` on is known to be high enough. When they meet, no value is unknown, so `lo` is exactly the first one that is high enough.

If no value is high enough, `hi` never moves and `lo` ends one past the end. So when the block runs to the end of the list, stepping back one still gives the last copy. The test `end-of-list` checks this.

### When the target is missing

The first search always returns a position, even with no copy to find. The picture below looks for 5 in a list that has none. Its code runs both searches and trusts them.

<figure data-figure="missing"></figure>

Both searches end on the same cell, so the code returns `[4, 3]`. That is the test `gap-between-values`.

So check what the first search found. If it is past the end, or the value there isn't the target, return `[-1, -1]`.

Check for "past the end" first. An empty list, or a target above every value, has nothing there to read.

### Cost

Each look at least halves the blanks, so 100,000 values need at most 17 looks in each search. Two searches are still O(log n) time. Only a few positions are kept, so space is O(1).
