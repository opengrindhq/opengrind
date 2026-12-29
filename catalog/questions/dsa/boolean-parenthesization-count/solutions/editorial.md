## Try every last operator

The operands never move, but the grouping decides the result. In the first example, `T^F|T`, one grouping is true and the other is false. A longer expression has far too many groupings to write out one by one.

So look at the end. Whatever the grouping, exactly one operator is evaluated last. By then everything on its left is one result, and so is everything on its right.

<figure data-figure="last-one"></figure>

We don't know which operator is last, so let each one take a turn. Count the groupings of the left side and of the right side in the same way. Every left grouping goes with every right grouping, so the counts multiply. Then add up the choices.

The picture below does this for the first example. Each box is a stretch, a run of neighbouring operands. Watch the small grid: it pairs the ways of the two sides. At the last step, look for boxes that ask for the same stretch again.

<figure data-figure="every-split"></figure>

No grouping is missed, because each has a last operator. None is counted twice, because it has only one. But each extra operand triples the number of boxes. For `n` operands that is O(3ⁿ) time. The calls go at most `n` deep, which is O(n) space.

## Count each stretch once

There are not many different stretches. A stretch is only a first operand and a last one, so `n` operands have about `n²/2` of them. Count each one once and write the counts down.

What must we write down? The question asks only for true groupings, so it is tempting to keep only those. The picture below shows, for each operator, which pairs of sides give true.

<figure data-figure="true-pairs"></figure>

OR and XOR can both be true with a false side. So keep two counts for each stretch: its true groupings and its false ones. Those two numbers are all a longer stretch needs to know.

Both sides of a stretch are shorter than the stretch. So fill a table from short stretches to long ones. The picture below fills it for the fourth example, `T^T&F|T`. The blue and orange cells are always finished before they are read. The top right cell is the whole expression.

<figure data-figure="stretches"></figure>

Filling a table of stretches from short to long is called interval dynamic programming.

### Where it goes wrong

XOR is true only when the sides differ. Count it like OR and `T^T^T^T` gives 5, but every grouping of it is false.

Dropping the false counts fails too. On `F|F|F|F|F|T` all 42 groupings are true, yet every one of them has a false side somewhere.

The operator after operand `k` sits at `2k + 1` in the string, because operands take the even places.

The counts grow very fast, so reduce them modulo 1000000007 at every step. A product of two reduced counts still needs a 64-bit integer. In JavaScript it needs `BigInt`.

### Cost

There are about `n²/2` stretches, and each tries fewer than `n` last operators. That is O(n³) time. The longest input has 100 operands, which makes 166,650 tries. The two tables take O(n²) space.
