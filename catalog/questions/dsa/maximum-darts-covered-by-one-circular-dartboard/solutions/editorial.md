## Try the circles through each close pair

Counting the darts on one board is easy: measure from its centre to every dart. The hard part is where to put the centre. It can be anywhere on the wall, so there are endlessly many boards to try.

A natural guess is to centre the board on each dart in turn. The picture below tries that on the first example.

<figure data-figure="centre-on-dart"></figure>

It finds two darts, but the answer is three. The best spot is between the darts. So we need another short list of spots, one that is sure to include a best one.

### Slide the board to its darts

Take a board that covers the most darts, and say it covers at least two. We don't know where it is, but we can move it without losing a dart. The picture below shows how.

<figure data-figure="slide"></figure>

A dart can only leave the board by crossing its edge. So if we stop when a dart is on the edge, nothing is lost. The edge may also meet a new dart from outside, and that only helps.

So **some best board has two darts exactly on its edge**. We only need to try boards like that.

### Two boards for each pair

How many boards of radius `r` have the same two darts on the edge? The picture below takes C and D from the example.

<figure data-figure="two-centres"></figure>

In the code, `d2` is the squared distance between the two darts, and `d` is the distance. Half the gap is `d / 2`, so the centre is `h = sqrt(r² - d2 / 4)` from the halfway spot.

The step from C to D is `(dx, dy)`. Turned by a right angle, it becomes `(-dy, dx)`. Divide that by `d` to make it one unit long, then multiply by `h`. Add the result to the halfway spot for the first centre, and subtract it for the second.

Two cases need care:

- **The darts are farther apart than the board is wide.** No board covers both, so skip the pair. Without the skip, the code takes the square root of a negative number.
- **They are exactly that far apart.** Then `h` is 0, and both centres are the halfway spot. Counting it twice does no harm.

### The whole walk

Now go through every pair, count the darts on its two boards, and keep the best count. In the picture below, follow one pair at a time: its panel shows the two boards, and its row shows the counts.

<figure data-figure="close-pairs"></figure>

A board that covers only one dart needs no pair. That is why the best starts at 1, which is also the answer when every pair is too far apart.

### Darts on the edge

The two darts of the pair are on the edge, so their distance from the centre should be exactly `r`. But the centre comes from square roots, and rounding can put a dart a hair outside.

Take darts at `[33, 21]` and `[33, 22]` with radius 3. A plain `<= r * r` loses a dart on each board and returns 1. The answer is 2. So the code allows a tiny extra, `1e-6`, on the squared distance.

### Cost

With n darts there are about n² / 2 pairs. Each has at most two boards, and each board is checked against all n darts. That is O(n³) time. For 100 darts it is about a million checks. Only a few numbers are kept, so it is O(1) space.
