## Reverse every piece and recount

A reversal moves many numbers at once, so it is hard to see which piece helps. The safe way is to try them all.

Pick a start and an end for the piece. Reverse it, add up all the gaps of the new list, and keep the highest score. The picture below does this on the first example, one piece at a time. Watch how often the score comes back the same.

<figure data-figure="every-piece"></figure>

No piece is skipped, so the answer is right. But a list of `n` numbers has about `n² / 2` pieces, and each recount reads the whole list. That is O(n³) time, with O(n) space for the new list. At 30,000 numbers it would never finish.

## Judge a piece by the gaps at its edges

Most of each recount is wasted. Inside the piece, the same numbers are still neighbours, only in the opposite order. A gap has no direction, so those gaps stay the same.

<figure data-figure="two-edges"></figure>

So start from the untouched total and ask how much the edges can add. There are two kinds of piece.

### Pieces that touch an end

A piece that starts at the first number has only one edge inside the list. Reversing it puts the first number beside the number after the cut. A piece that ends at the last number works the same way from the other side.

So one gap goes and one comes. There are `n - 1` cuts, and each takes two subtractions. The picture below tries them all.

<figure data-figure="one-cut"></figure>

### Pieces in the middle

A middle piece changes two gaps. Trying every two cuts would be O(n²), still too slow. Instead, draw each gap as a bar on the number line, from its smaller number to its larger one.

<figure data-figure="far-bars"></figure>

When the two old bars stand apart, both new bars must cross the space between them. The gain is twice the width of that space. It doesn't matter which bar comes first in the list, or which way each pair is written.

When the two old bars overlap, nothing is gained.

<figure data-figure="overlap-bars"></figure>

This holds for any overlap. The old bars already cover everything between the lowest and highest of the four numbers once, and the part between the middle two twice. No way of pairing four numbers covers more.

So we want the two bars that stand farthest apart. That needs only two numbers: the earliest end of any bar, and the latest start of any bar. One pass over the pairs finds both. Other bars may lie in the space between them, and that is fine: only the two chosen gaps change.

<figure data-figure="widest-space"></figure>

The two bars are 3 beside 2 and 9 beside 7. The piece between them, 2, 6, 9, is the one to reverse.

### Why nothing is missed

Every piece touches an end or it doesn't, so one of the two passes covers it. In the second pass, the two bars come from different pairs whenever there is a space. Two pairs that share a number have bars that touch, so there is always a piece between the two we found.

If no two bars stand apart, the middle gain is zero or less. The best gain from an end is never below zero, because reversing one number costs nothing. Taking the larger of the two settles it.

Both kinds are needed. On `[6, 1, 2, 9, 10, 3]`, trying only the ends gives 26, but the answer is 35. On `[1, 2, 3, 10, -5]`, trying only the middle gives 26, but the answer is 30. Only one reversal is allowed, so take the larger gain and never add them.

### Cost

Three passes over the list, with constant work at each number, take O(n) time. A few running values take O(1) space. The total can reach about 6 billion, so keep it in 64 bits.
