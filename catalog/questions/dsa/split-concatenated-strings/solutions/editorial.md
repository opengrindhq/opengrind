## Try every flip

There are three choices to make at once: which pieces to flip, where to cut, and which way to read. The flips are the trouble. Each piece can be flipped or not, so every extra piece doubles the number of rings.

The direct way is to build them all. For each ring, try every cut, read it both ways round, and keep the largest line.

The picture below does this on `["azb", "cd", "fe"]`. Three pieces make eight rings, and each ring has 7 cuts and 2 directions, so 14 lines.

<figure data-figure="every-ring"></figure>

Nothing is missed, so the answer is right. But 50 pieces make 2⁵⁰ rings, over a quadrillion. With `n` pieces and `L` letters in all, this takes O(2ⁿ × L²) time. It needs O(L) space.

## Largest form per string, then cut

Decide the cut first, and the flips become easy.

Say the cut falls inside one piece. The line starts with the letters after the cut, and ends with the letters before it. The other pieces fill the middle. Each keeps its own places there, because a piece has the same length whichever way it is turned.

<figure data-figure="one-cut"></figure>

So no uncut piece affects another. Each one goes in its larger form: itself or its reverse, whichever is larger.

### The cut piece needs both forms

The cut piece is different, because its letters are split between the two ends of the line. Its larger form may be the wrong one to cut.

<figure data-figure="both-forms"></figure>

So for the cut piece, we try every cut of both forms.

### Reading the other way

Going round the other way meets the pieces in the opposite order, each one reversed. We already choose how each piece is turned, so only the order is new. Do all the work twice: once on the list, once on the list reversed.

The picture below runs the whole method. Watch the grid at the bottom: it has one cell for each cut piece and each order.

<figure data-figure="walk"></figure>

Eight rings have become six cells. The top row stops at `zbdcfea`. The answer, `zbfedca`, needs the other order.

### Why it's correct

The best line has a cut in some piece, one form of that piece, and one direction. We try all of those. For each, putting the uncut pieces in their larger forms gives the largest middle. So one of the lines we build is the best one. Settling each uncut piece by itself like this is a greedy choice. It is safe because no other choice depends on it.

A near miss is to turn every piece, the cut one included, to its larger form. On the fourth example it cuts only `bza`, so its best line is `zafedcb`. The answer starts `zb`.

### Cost

A piece with `m` letters has `m + 1` cuts in each of its 2 forms. Over all pieces and both orders, that is at most `8L` lines. Building and comparing a line takes O(L), so the time is O(L²). With 2,500 letters, that is about 10,000 lines. We keep only a few lines at a time, so the space is O(L).
