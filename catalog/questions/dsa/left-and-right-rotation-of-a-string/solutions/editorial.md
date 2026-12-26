## Cut and join

One rotation by a small `d` is easy to do by hand. The hard parts are a `d` far larger than the text, and getting the right rotation from the same idea.

Start with the plain way: make `d` moves. One left move takes the first letter to the end, and every other letter slides one place. That is correct but slow. With `n` letters in the text, `d` moves cost O(n · d) time. At 100,000 for both, that is about 10 billion steps for each rotation.

### Most moves change nothing

The picture below makes the left moves one at a time on `text = "xyzw"`, with `d = 8`. Watch the row after the fourth move.

<figure data-figure="full-turn"></figure>

After `n` moves every letter has moved once, and the text is back. We call that a full turn. So take off as many full turns as fit in `d`. The moves left over are the remainder, `k = d % n`, and `k` is always smaller than `n`.

This saves most of the work when `d` is large. It saves nothing when `d` is smaller than `n`. But the picture shows a second thing: after `k` moves, the first `k` letters stand at the end in their old order. So we don't have to make the moves at all. We can take all `k` letters at once.

### One cut for each rotation

Cut the text into a front piece and a back piece. Then join them the other way round. Only the place of the cut differs between the two rotations. The picture below makes both on the first example, `"interview"` with `d = 3`.

<figure data-figure="two-cuts"></figure>

For the left rotation, the front piece is the first `k` letters, so cut at `k`. For the right rotation, the back piece must be the last `k` letters, so cut at `n - k`.

### Why it's correct

A left rotation by `k` moves the first `k` letters behind the rest and keeps both groups in order. Swapping the two pieces does exactly that. The right rotation brings the last `k` letters in front of the rest, which is the same swap with the cut at `n - k`. Taking off full turns is safe, because each one gives back the same text. That holds in both directions, since a right move undoes a left one.

When `d` is a multiple of `n`, `k` is 0. One piece is then empty and the other is the whole text, so both rotations equal the text. A text of one letter always ends up here.

### Two near misses

**Cutting at `d` itself.** This works only while `d` is at most `n`. The picture below tries it on `"pqrstu"` with `d = 100000`.

<figure data-figure="cut-past-end"></figure>

Python and JavaScript return the text unchanged. C++ and Java stop with an error, since the cut is outside the text.

**Using one cut for both.** The picture below cuts `"interview"` at 3 for the right rotation as well.

<figure data-figure="same-cut-twice"></figure>

This mistake can hide. When `k` is 0 or exactly half of `n`, the two rotations are equal, so the wrong cut still passes. So test the right rotation on a `k` that is neither.

### Cost

Each rotation copies every letter once, so the time is O(n), whatever `d` is. The pieces and the two answers take O(n) space.
