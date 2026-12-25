## Rescan for the largest pile

Every operation shrinks a pile, so the best pile to halve keeps changing. We have only `k` operations, and each one should remove as many stones as it can.

A larger pile never gives fewer stones than a smaller one. So halve the largest pile. Then look again, because the pile you halved may not be the largest any more.

The simplest way reads every pile before each operation. The picture below runs this on the fourth example, `piles = [12, 2, 27, 5]` with `k = 4`. Watch the stones removed, in the last column: the numbers never grow from top to bottom.

<figure data-figure="largest-each-time"></figure>

### Why it's correct

Taking the most stones now could, in theory, spoil a later choice. Here it can't. A pile only shrinks, so each piece it gives is no larger than the one before.

We always take the largest piece on offer. Any piece not yet on offer waits behind one at least as large. So every piece we leave is no larger than any piece we took, and no other `k` pieces can add up to more. This is a **greedy** method: the best choice now is also part of the best plan.

### Where it goes wrong

**Taking turns.** It feels fair to halve the piles in order. But a small pile gives almost nothing, and a large one may deserve several operations. On the same piles, this version leaves 24 stones instead of 17.

<figure data-figure="in-turn"></figure>

**Rounding the wrong way.** A pile of 7 loses 3 and keeps 4. Writing the new size as `size // 2` keeps only 3, one stone too few. Work out what is removed first, then subtract it.

### Cost

Each operation reads all `n` piles, so the time is O(n · k). With 100,000 piles and 100,000 operations, that is 10 billion reads, which is too slow. The copy of the piles takes O(n) space.

## Max-heap of the pile sizes

One operation changes one pile, yet the scan reads all of them again. We only ever ask one question: which pile is the largest now?

A **max-heap**, one kind of priority queue, answers that without a scan. It keeps its largest item in front. Taking that item out, or putting a new one in, costs O(log n).

1. Put every pile in the heap.
2. Take the front pile and work out what it keeps.
3. Put the kept size back.
4. After `k` operations, add up the heap.

In the picture below, orange is the pile being halved, and blue is what goes back. Watch where the blue one lands.

<figure data-figure="largest-in-front"></figure>

### Why it's correct

The kept size goes back before the next operation, so the heap always holds the current sizes. Its front is the largest pile, the same choice the scan makes. If two piles tie, either one is fine, because they are the same size.

When every pile holds one stone, the operations left remove nothing. The code still runs them, and the total stays the same.

### Where it goes wrong

**Using a min-heap.** Java's `PriorityQueue` puts the smallest item in front, so give it the reverse order. Python's `heapq` does the same, so the code here stores each pile as `(-size, size)`. The largest pile has the lowest first number, so it comes out first.

### Cost

Filling the heap costs at most O(n log n). Each of the `k` operations takes one size out and puts one in, for O(log n). The total is O((n + k) log n) time, and the heap takes O(n) space.
