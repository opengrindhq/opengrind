## Put each value in place, one pair at a time

The position in a pair is not where its value ends up. It is only where the value goes in. Later pairs can still move it.

So we can't read the answer straight from `index`. The simplest way is to do what the question says. Start with an empty target and take the pairs from left to right. Put each value in at its position, after everything from that position onward has moved one place right.

The picture below runs this on the second example. Watch 9: it goes in at position 0, and ends at position 2.

<figure data-figure="place-in-order"></figure>

Most languages have one list operation that makes room and puts the value in. In Python it is `insert`, and in JavaScript `splice` can do it.

### Why it is correct

After each pair, our list is exactly the target the question describes at that moment. It starts equal, both empty, and each step makes the same change to both. So they are still equal after the last pair.

Every position is also valid. Before pair `i`, the target holds `i` values, and `index[i]` is at most `i`. The value goes in before one of them, or right after the last.

### Moving, not replacing

A tempting shortcut starts with a zero in every place and writes each value at its position. The picture below tries it on the same pairs. Watch what happens to 9 in the second step.

<figure data-figure="write-over"></figure>

When two pairs name the same position, the second value replaces the first. The test `overwrite-trap` is the smallest case: 7 and 8 both go to position 0. The answer is `[8, 7]`, but this version returns `[8, 0]`.

### The order of the pairs matters

The other slip is to take the pairs from the last one to the first. The picture below does that with four values that all go to the front.

<figure data-figure="from-the-back"></figure>

Each value goes in front of the ones already there. So the last pair must be the last to go in. Reading from the back turns this whole answer around, and the test `reverse-front` catches it.

### Cost

Finding the place is quick, but making room is not. A value that goes to the front moves everything already in the target. With `n` pairs that is up to 0 + 1 + 2 + … + (n − 1) moves, so the time is O(n²). The target takes O(n) space.

For 100 pairs, that is at most 4,950 moves, which is very little work. There is a faster way for very long lists: a balanced tree that knows the size of each part does it in O(n log n). At this size it only adds code, so the direct way is the one to write.
