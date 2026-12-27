## Count by the leftmost piece

A strip 25 columns wide already has more than 19 million tilings, so we can't build them all and count. We need to count tilings without listing them.

Every tiling has to cover the leftmost column somehow. So ask how it does that, and what strip is left afterwards. If the rest is just a shorter strip, we can reuse its count.

Two of the pieces are easy:

- A domino fills one column. The rest is a strip one column shorter.
- A square fills two columns. The rest is two columns shorter.

The L-tromino is the hard one, because it leaves a jagged edge. The picture below shows what must come next.

<figure data-figure="notch"></figure>

So an L never starts a tiling alone. It comes as a locked pair, three columns wide, and the pair can lie two ways. After it, the edge is straight again.

That leaves three kinds of start: a domino, a square, or an L pair. The next picture sorts all the tilings of a strip 3 columns wide this way.

<figure data-figure="starts"></figure>

The same sorting works for any width. Write `f(n)` for the number of tilings of a strip `n` columns wide. Then:

`f(n) = f(n - 1) + f(n - 2) + 2 × f(n - 3)`

An empty strip counts as one tiling, with no pieces. That 1 is right: once the first pieces fill the strip exactly, there is one way to finish. A start that is wider than the strip adds 0.

Now fill in the counts from width 1 up, so each sum only needs counts we already have. In the picture below, watch the tints. Each share in the top rows comes from the total with the same tint in the bottom row.

<figure data-figure="counts"></figure>

A rule that builds each count from earlier ones is called a recurrence. Filling in the counts from small to large is dynamic programming.

### Why it's correct

Each tiling has exactly one start, so it falls in exactly one group. None is missed and none is counted twice. After the start, the rest can be any tiling of the shorter strip, so the group's size is that strip's count.

### The formula that almost fits

A similar puzzle has no squares, but lets dominoes lie flat. Its formula is `2 × f(n - 1) + f(n - 3)`, and many people remember it. It gives the right answers here up to `n = 3`. At `n = 4` it gives 11, but the answer is 9. These are the two extra tilings:

<figure data-figure="flat-domino"></figure>

With only upright dominoes, nothing can sit between the two L pieces. The other flat tilings do no harm to that formula. Two flat dominoes, one above the other, cover the same cells as our square.

### Keep the numbers small

The counts roughly double with each column, so take the remainder at every step. Left until the end, they pass the largest signed 64-bit integer before width 65.

Even with the remainder, one sum adds up to four values just under `10^9 + 7`. That is about 4 billion, too big for a signed 32-bit integer. So C++ and Java add in 64 bits.

### Cost

Each width takes one short sum, so the loop takes O(n) time. The list of counts takes O(n) space. Each step reads only the last three counts, so keeping just those three would cut the space to O(1).
