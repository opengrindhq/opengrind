## Scan for the biggest pile each second

One second is easy: find the biggest pile and shrink it. The catch is that the biggest pile changes. The one we just shrank may drop behind the others, and later it may be the biggest again.

The direct way is to look again every second. Read all the piles, remember the position of the biggest, and replace it with its square root, rounded down. After `k` seconds, add the piles up.

The picture below runs this on the fourth example, `gifts = [10, 50, 30, 6]` with `k = 4`. Each step adds a row. Watch how little changes from one row to the next.

<figure data-figure="scan"></figure>

### Why it's correct

Every pile is read every second, so the biggest one can't be missed. If two piles tie, it doesn't matter which one we pick. One of them shrinks and the other stays, so the same sizes are left either way.

### Where it goes wrong

It is tempting to put the piles in order once and then shrink the first `k` of them. That forgets that a pile can be picked again. The picture below runs that version on `gifts = [100, 9]` with `k = 2`.

<figure data-figure="order-once"></figure>

### Cost

Each second reads all `n` piles, so the time is O(k · n). Here that is at most 1,000 × 1,000, or a million reads, which is fast enough. The copy of the piles takes O(n) space.

## Keep the piles in a max-heap

Each second changes one pile, and yet the scan reads all of them again. That waste grows with the number of piles.

A second asks only one question: which pile is the biggest now? It never asks how the others are ordered. So we want something that hands over its biggest item and takes in a new one, both cheaply. That is a **max-heap**, the usual way to build a priority queue. Its biggest item is always on top, at the front of the list.

1. Put every pile in the heap.
2. Each second, take the top pile and put its square root back, rounded down.
3. After `k` seconds, add up everything in the heap.

In the picture below, watch the 7. It goes in behind bigger piles, and comes back to the front once they have shrunk.

<figure data-figure="front-pile"></figure>

### Why it's correct

Every pile we take out goes back in, smaller, before the next second starts. So the heap always holds exactly the piles as they are now, and its top is the biggest of them. A pile that needs picking twice comes back to the top by itself.

A pile of 1 stays at 1, because the square root of 1 is 1. Once the top is 1, every pile is 1, and the seconds left change nothing.

### Where it goes wrong

- **Using a min-heap.** Java's `PriorityQueue` and Python's plain `heapq` functions put the smallest item on top. Give Java the reverse order. Python has max-heap functions such as `heapreplace_max` from version 3.14. In an older version, store each size as a negative.
- **A total that is too small a type.** A thousand piles can hold close to 10^12 gifts, so add them up in a 64-bit integer.

### Cost

Building the heap from a full list takes O(n). Each second takes one pile out and puts one back, for O(log n). The total is O(n + k log n) time, and the heap takes O(n) space.

Two versions here do a little more. The Java one adds the piles one by one, and the C++ one empties its heap to add them up. Each of those can take O(n log n) in place of O(n).
