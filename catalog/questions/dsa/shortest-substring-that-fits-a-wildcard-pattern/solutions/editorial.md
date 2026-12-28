## Earliest next piece for each start

The stars could stand for endless strings. But they only cut the pattern into three fixed pieces. What we don't know is which copy of each piece to use.

The plain way tries every start. If the first piece begins there, scan right for the middle piece, then on for the last one. It is correct, but each start reads the same letters again. With 100,000 starts that can be billions of comparisons.

### Take the earliest copy

Fix one copy of the first piece. The middle piece may then have several copies after it. The picture below tries two of them on a small text of its own.

<figure data-figure="earliest-copy"></figure>

Whatever comes after the later copy also comes after the earlier one. So the earliest middle piece never hurts, and it may let the last piece come sooner. The same holds for the last piece: the earliest copy ends the fit soonest.

So each start needs only two answers. Where is the next middle piece after this place? Then, where is the next last piece?

### Write the answers down first

We can work out both answers for every place before trying any start. Fill two rows from right to left. If a piece begins at a place, that place is the answer. If not, the answer is the same as one place to the right.

The picture below does this for the first example, `mississippi` with the pattern `s*ss*i`.

<figure data-figure="next-copies"></figure>

This is called a next-occurrence table. Now each start costs two looks. In the next picture, watch where each look lands: just after the piece before it, so two pieces never share a letter.

<figure data-figure="every-start"></figure>

### Why every start must be tried

The earliest copy is right for the middle and last pieces, because the start is already fixed. It is wrong for the first piece. In the example, the first `s` gives 6 letters and the next one gives 5. On `axxxxxac` with the pattern `a**c`, stopping at the first `a` returns 8, but the answer is 2.

### Mark the copies in one pass

The rows need to know where each piece begins. Comparing a piece at every place could take `n × m` steps, where `n` is the length of `s` and `m` the length of `p`. A long piece of one repeated letter does that.

Say some letters matched and the next one differs. The end of what matched may also begin the piece. We keep that part and read on. How much to keep depends on the piece alone, so we work it out first. The code calls these numbers `fail`.

The two pictures below use the fourth example, `aaabaaba`, where the only piece is `aaba`.

<figure data-figure="letters-to-keep"></figure>

<figure data-figure="mark-copies"></figure>

These numbers are the prefix function, and the search that uses them is Knuth-Morris-Pratt, or KMP. After a full copy we also keep letters, because the next copy can begin inside this one.

### Empty pieces

An empty piece fits at every place, the end of the text included. On `s = "a"` with the pattern `a**`, both empty pieces sit after the last letter. Leave that place out and the code returns -1 instead of 1.

### Cost

In the pass, each letter adds at most one to the match, and each use of `fail` shortens it. So marking the three pieces takes O(n + m) time. Filling the rows and trying the starts take O(n). The total is O(n + m) time, and the rows and `fail` numbers take O(n + m) space.
