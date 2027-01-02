## Try every swap

One swap can open the way to another, and a swap deep inside the string matters as much as one at the front. So which swaps should we make?

The simplest answer is all of them. Keep a list of the strings found so far, starting with `s`. Take each one in turn and make every swap it allows. A new string joins the list, and one we have seen before is left out. When the list has no string left to try, the largest one in it is the answer.

It is enough to swap the shortest good piece at a position with the shortest one right after it. A longer good piece is only several short ones in a row, so moving it is a few small swaps.

The picture below runs this on the last example, `1011011000`. Watch how often a swap leads back to a string already in the list.

<figure data-figure="every-swap"></figure>

No reachable string is missed, because every swap from every string is followed. But the number of strings can be huge. Eight different pieces in a row already have 40,320 orders, before counting any swap inside them. Call the number of reachable strings `r`. The cost is O(r × n²) time and O(r × n) space, and `r` grows much too fast.

## Split into pieces, improve inside, sort

All those strings were built from the same few pieces in different orders. If we can name the pieces, we can choose the best order directly.

Read the string as a line that goes up for a `1` and down for a `0`. It starts on the ground and never goes below it. Each time it is back on the ground, one piece ends. The picture below finds the pieces of the first example this way.

<figure data-figure="cuts"></figure>

Two good pieces that touch start and end at the same height. So a swap only changes the order of neighbours at one height, and it never breaks the `1` and `0` around them. That leaves two separate jobs:

- **Inside a piece.** Take off its first `1` and last `0`. What is left is a good string, or nothing. Make it as large as possible in the same way.
- **Between the pieces.** Swapping neighbours can produce any order. Put the largest piece first, then the next largest, and so on.

The picture below does both on the last example. Each box is one string, and the boxes under it are the insides of its pieces. Watch that no string puts its pieces in order until every inside under it is finished.

<figure data-figure="inside-first"></figure>

Solving a string by solving smaller strings of the same kind is called recursion.

### Why this is the largest

A piece touches the ground only at its end, so no piece is the beginning of a different one. Two different pieces therefore differ at some place inside both. The one with the `1` there should come first, whatever follows.

Improving an inside keeps the piece's length and only makes the piece larger. So it can never hurt, wherever the piece ends up.

The order of the two jobs matters. In `11011000111000` the second piece is larger as it stands. But the first can become `11100100`, which beats `111000`. Sorting before the insides are finished gives `11100011100100` instead of `11100100111000`.

Length is no guide either. In `11010100111000` the shorter piece, `111000`, is the larger one and goes first.

### Cost

Pieces can sit inside each other up to `n / 2` deep. At each depth, reading, sorting and joining the pieces costs at most O(n log n). That makes O(n² log n) time. Each open call keeps its own copies of its part of the string, so the space is O(n²).
