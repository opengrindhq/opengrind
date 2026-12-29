## Try every target

Moving one cut makes one piece sweeter and the piece beside it less sweet. So you can't place the cuts one at a time and be sure of each.

Trying every split is hopeless too: 30 chunks and 9 cuts already have about 10 million splits.

Choosing the cuts is hard, but checking a target is easy. Suppose every piece must reach some sum, the target. Add chunks from the left, and close the piece as soon as its sum reaches the target. Then start the next piece.

The picture below does this for the fourth example, which needs four pieces. It checks target 2, then target 3. Watch the last chunk.

<figure data-figure="count-pieces"></figure>

Closing early is safe. A longer piece only takes chunks from the pieces after it. So no other split makes more pieces that all reach the target. Taking the best option at each step like this is called greedy.

The count doesn't have to be exactly `k + 1`. With more pieces than that, join spare ones to their neighbours, and no sum gets smaller. Chunks left over at the end join the last piece. With fewer, the target is too high.

The smallest chunk is a target that always works, because every piece holds at least one chunk. So start there and climb. The picture below runs this on the first example.

<figure data-figure="try-each"></figure>

### Cost

Each target takes one pass over the `n` chunks. The number of targets can grow with the total sweetness, S. That is O(n × S) time and O(1) space. In one of the large tests the answer is 1,981,255, and a pass covers 50,000 chunks. That is far too slow.

## Binary search on the smallest piece

Look at the piece counts from the climb: 4, 3, 2, 2, 2, 1. They never go up. If every piece reaches a target, every piece also reaches any lower one.

So the targets split once: those that work, then those that are too high. One count in the middle settles a whole side.

Keep two targets, `lo` and `hi`, with the answer always between them. `lo` starts at the smallest chunk, which always works. `hi` starts at the total, since no piece can hold more. Then count the pieces for the middle target, `mid`.

- If `mid` makes enough pieces, drop every lower target. Move `lo` onto `mid`, which may be the answer.
- If it makes too few, drop `mid` and every higher target. Move `hi` to `mid - 1`.

The picture below runs this on the first example. Watch how many targets each count crosses out.

<figure data-figure="halve-targets"></figure>

Four counts settle all ten targets. Halving a range of possible answers like this is called binary search on the answer.

### Why it's correct

A target is dropped for one of two reasons: it is too high, or a higher one also works. The answer is neither, so it is never dropped.

`mid` rounds up, so it is always above `lo`. Either move then makes the range smaller. Rounding down would leave `lo` in place when two targets remain, and the loop would never end. The first example catches that.

### Two traps

`k` cuts make `k + 1` pieces. Asking for only `k` lets in targets that are too high. For chunks 1 and 5 with one cut, that mistake returns 6, but the answer is 1.

It is also tempting to share the total evenly. For the same two chunks the even share is 3. But a chunk can't be broken, so one piece is just the 1.

### Cost

Each count is one pass over `n` chunks. The total is at most 500 million, so about 29 counts are enough. That is O(n log S) time. A count keeps only the running sum and the number of pieces, so extra space is O(1).
