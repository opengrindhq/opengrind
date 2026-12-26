## Cut chunks off the front

The order never changes, so making a full chunk is easy. The care goes into the last chunk, and into how often each element is copied.

The plainest way is to work on a copy, called the rest. Take its first `size` elements as a chunk. Keep everything after them as the new rest, and go on until it is empty.

In the picture below, watch the orange row. Those elements are copied again, but they are not in a chunk yet.

<figure data-figure="front"></figure>

The chunks come out right. Each cut takes the next elements in order, and the loop stops when nothing is left.

The cost is in the orange row. With `n` elements there are about `n / size` cuts, and each one copies everything still left. For 100,000 elements and a `size` of 1, that is about 5 billion copies. The time is O(n² / size), and the space is O(n).

## Cut at each start

You don't need to keep the rest at all. If you know where a chunk starts, you can copy it straight out of `nums`.

And you do know. The first chunk starts at position 0. Every chunk before the last is full, so each start is `size` positions after the one before. A chunk ends at `start + size`, or at the length of the array if that comes first. The end is the first position not taken.

The picture below runs this on the same array. Watch where each chunk stops and the next one starts.

<figure data-figure="starts"></figure>

### Why it's correct

Each chunk starts exactly where the one before it stopped, so no element is skipped or taken twice. The loop goes on only while the start is less than the length, so every chunk holds at least one element.

That one condition covers the edges too:

- An empty array has no start inside it, so the answer is an empty list.
- If `size` is larger than the length, the first chunk takes everything.
- If the length divides evenly, the next start equals the length, and the loop stops with no empty chunk.

### The traps

Both traps come from counting chunks first. Dividing the length by `size` and rounding down counts only the full chunks. The picture below shows what that loses on the test `short-tail-trap`.

<figure data-figure="dropped"></figure>

Always adding one more chunk saves those elements. But it goes wrong when nothing is left over, as on the test `exact-multiple-trap`.

<figure data-figure="extra"></figure>

A count does work if you round the division up. The Java solution does this, because a Java array needs its length before it is filled.

### Cost

Each element is copied into a chunk once, so the time is O(n), whatever `size` is. The chunks hold all `n` elements, so the space is O(n). Beyond the answer, the code keeps only a few numbers.
