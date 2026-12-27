## Walk both lists together

The two lists are cut in different places. A source segment can end while the destination segment still has room, or the other way round.

### Why pairing fails

It is tempting to pair the segments: `src[0]` goes into `dst[0]`, `src[1]` into `dst[1]`. Each pair moves the smaller of its two sizes. The picture below tries that on `src = [3, 2]` and `dst = [1, 4]`. Watch the red boxes.

<figure data-figure="paired"></figure>

The leftovers are lost. Two bytes stay behind, although the next destination segment has room for them.

### Move one byte at a time

We could follow the rules exactly and copy byte by byte. When a segment is used up, go to the next one on that side. This is correct. But 100,000 segments of 10,000 bytes make a billion bytes, so it takes a billion steps.

Most of those steps are the same. Nothing changes until a segment is used up.

### Jump to the next cut

So move all of those bytes at once. Keep a position in each list, `i` and `j`, and two amounts:

- `avail`: the bytes left in the current source segment.
- `room`: the room left in the current destination segment.

The smaller amount is as far as we can go before something is used up. Add it to `copied`, and subtract it from both `avail` and `room`. Whichever reaches 0 is used up, so that side moves to its next segment. The other side keeps its leftover.

The picture below runs this on the fourth example. It gives every byte a box, and every free place a box below it. The braces show `avail` and `room` at the start of each step that moves bytes. Both begin at the same place, and the copy goes to the end of the shorter one.

<figure data-figure="walk"></figure>

Two positions that each move only forward like this are called two pointers.

An empty segment needs no special case. The smaller amount is 0, nothing moves, and the position moves on. A step that copies 0 bytes is not the end. If we stop there, the fourth example returns 2, not 7.

### Why the count is right

Each step copies bytes the rules allow: the next bytes of the source, into the next free room. A segment is left only when nothing remains in it, so no byte and no room is skipped. The loop ends only when one list has no segment left, which is exactly when the copy must stop.

Check the end of a list before reading the next size. When the last segment is used up, there is no next one to read.

### Cost

Each step uses up at least one segment. With `n` source and `m` destination segments, there are fewer than `n + m` steps, however large the segments are. That is O(n + m) time. We keep five numbers, so it is O(1) space.

### If only the count matters

The copy stops when the smaller side runs out. So the count is also the smaller of the two totals: `min(sum(src), sum(dst))`. That is just as fast, and it is a good check on the walk.

The walk also knows where each piece goes: `step` bytes from segment `i` into segment `j`. A real copy needs that, and interviewers usually ask for it next.
