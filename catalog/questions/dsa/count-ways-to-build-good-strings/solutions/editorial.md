## Recurse on the remaining length

The strings are easy to picture and far too many to list. With blocks of one character, length 100 alone has 2^100 of them. So we have to count without writing them out.

Look at the last block of a string. Take it off, and a shorter string is left, built by the same rules. The picture below does this to every string of length 7, with zero blocks of 2 and one blocks of 3.

<figure data-figure="last-block"></figure>

Every string that isn't empty lands in exactly one group, because its last character says which block came last. So the count for a length is the sum of two shorter counts. A block longer than the length can't be its last block, so it adds nothing.

Length 0 is where it stops. It has one string, the empty one.

That is already a recursion. Run it for every length from `low` to `high` and add the results. Step through the picture, which counts lengths 6 and 7. Every step but the last finishes one path down to a green circle, and that path is one good string. A red circle is a length no block fits.

<figure data-figure="take-off"></figure>

Watch for the orange circles in the last step. Length 7 asks for length 4, which length 6 had already worked out.

Nothing is missed, but the repeats pile up. When both blocks are 1 long, each extra character doubles the calls. That is O(2^high) time. The calls go at most `high` deep, so space is O(high).

## Count ways for each length, forward

A length always has the same count, whoever asks. So work each one out once and keep it.

Each length needs only shorter ones. So keep one box per length and fill them from left to right. Box 0 starts at 1. Every other box adds the box `zero` places back and the box `one` places back, if they exist.

Step through the picture. The purple box is being filled, and the blue boxes are the ones it adds. Every arrow starts further left than it ends, so the boxes it reads are already final. The last step adds the boxes from `low` to `high`.

<figure data-figure="boxes"></figure>

Filling a row of answers from the smallest up is called dynamic programming.

### Why nothing is missed

Each string is counted once, in the box for its length, under its own last block. That stays true when `zero` and `one` are equal: the blocks are the same length, but `00` and `11` are different strings.

The order of the loops matters. Lengths go outside and the two blocks inside. The other way round, all the zero blocks are placed before any one block. On the picture's example that gives 3 instead of 5, because `0011100` and `1110000` are never counted.

Box 0 must start at 1. Start it at 0 and every box stays 0.

The counts pass 32 bits within a few dozen lengths. Take the remainder at each box and at each addition of the final sum. This is safe, because the remainder of a sum depends only on the remainders of its parts.

### Cost

Each of the `high` boxes takes at most one addition, and the final sum reads each box at most once. That is O(high) time. The row of boxes takes O(high) space.
