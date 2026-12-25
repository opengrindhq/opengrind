## Scan for each cut's neighbour

Three cuts across and two cuts down already make 12 pieces. With 100,000 cuts each way, there are about 10 billion. We can't measure them all.

But look at what makes a piece. The cuts across divide the cake into strips. The cuts down divide it into strips the other way. Every cut runs right through the cake, so each piece is where one strip across meets one strip down. Its height comes from the first and its width from the second.

The picture below finds the largest piece of the first example this way. Watch the two directions being worked out separately.

<figure data-figure="two-strips"></figure>

So the largest piece is the tallest strip across times the widest strip down. Now we need the largest strip in each direction.

A strip ends at a cut, or at the far edge of the cake. It starts at the nearest cut before that, or at the near edge. The cuts come in any order, so the simplest way to find that start is to read every position. Do it for each end, and keep the largest gap.

The next picture runs this on the cuts across, then on the cuts down. The whole row is shaded at every step, because the scan reads all of it.

<figure data-figure="scan"></figure>

It is correct, because every strip is measured at its end. But each of the `n` cuts across costs a scan of `n` positions, and the same goes for the `m` cuts down. That is O(n² + m²) time. For 100,000 cuts, it is about 10 billion reads in each direction. The list with the edges takes O(n + m) space.

## Sort, then scan the gaps

The scan is slow because it searches for the same thing every time: the position just before this one. Sort the positions, and that is always the one on the left.

Put `0` and the full length in with the cuts, then sort. No cut lies between two neighbours in the sorted list, so each pair of neighbours is one strip. One pass over the list measures them all.

The picture below sorts the same positions. Now each step reads two of them, not the whole row.

<figure data-figure="walk"></figure>

### Why it's correct

Every strip lies between two neighbours in the sorted list, so none is missed. The tallest strip and the widest strip do cross, so their piece is really there. No other piece is taller or wider, so none is larger.

Both edges must be in the list. On a 10 by 3 cake with cuts across at 1 and 2, the tallest strip runs from 2 to the bottom edge. Leave out that edge, and the tallest strip comes out as 1 instead of 8.

The remainder comes last. Compare the real sizes first, multiply, and only then take the area modulo `10^9 + 7`. The area can be close to `10^18`, so it needs a 64-bit integer. In JavaScript, use `BigInt` for the multiplication.

### Cost

Sorting takes O(n log n + m log m) time, and the pass after it is linear. The two sorted lists take O(n + m) space.
