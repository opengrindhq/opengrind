## Try every first piece

A list of 100,000 numbers can have more ways to cut it than we could ever list. So we must count them without building them.

Start with the way that does build them. Grow the first piece from the left. Each time it holds exactly one `1`, cut there, and cut the rest of the list in every way. When a second `1` joins the piece, stop.

The picture below does this on `[1, 0, 0, 1, 0, 1]`. Each line is a choice of where to cut. Watch what hangs under each of the three first pieces.

<figure data-figure="every-way"></figure>

This is correct, because it tries every end a piece can have. But it takes at least one step for each way, and the ways can double with every other box. That is exponential time. The space is O(n), for the pieces and the calls in progress.

## Multiply the gaps between ones

The three branches in that tree had the same two cuts under them. The second cut never cared where the first one went.

Here is why. Take two neighbouring `1`s. They must be in different pieces, so a cut falls between them. There can't be two cuts there, because the middle piece would hold no `1`. So each pair of neighbouring `1`s has exactly one cut, and that cut can move freely between them.

How many places does it have? The next piece can start on any box after the first `1`, up to the second `1` itself. For `1`s at positions 0 and 3, those are boxes 1, 2 and 3. The count is the distance between the two `1`s.

Each place for one cut goes with every place for the others. So the numbers of places multiply. This is called the multiplication principle.

One walk is enough. Remember where the last `1` was. At each later `1`, multiply the answer by the distance back to it. In the picture below, watch the grid gain a row for each first cut, then a column for each second cut.

<figure data-figure="walk"></figure>

### Zeros at the ends

Zeros before the first `1` must join the first piece. Zeros after the last `1` must join the last piece. Neither adds a choice, so the walk starts at 1 way on the first `1` and ignores what follows the last.

<figure data-figure="ends"></figure>

If the list has no `1`, no piece can be good. The answer starts at 0 and nothing changes it.

### The trap: zeros are not places

It is easy to multiply by the zeros between two `1`s. But there is always one more place than there are zeros: 2 zeros give 3 places. When two `1`s touch, it wipes out the whole answer. The picture below runs that mistake on `[0, 1, 1, 0]`, the test `adjacent-pair`.

<figure data-figure="zeros-trap"></figure>

### Cost

Each number is read once, with constant work, so this is O(n) time. We keep the answer and one position, so it is O(1) space.

The answer grows fast. Five `1`s that are 1,000 apart already give 10^12 ways. Take it modulo 10^9 + 7 after every multiplication, in a 64-bit integer where the language has fixed sizes.
