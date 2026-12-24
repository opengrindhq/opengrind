## Try every set of cuts

Sorting a piece can't move a value into another piece. So a cut in the wrong place spoils the result, and it isn't clear which places are wrong.

The direct way is to try them all. A list of `n` values has `n - 1` places for a cut, and each is cut or not. For each choice, cut the list, sort each piece and join them. If the result is the sorted list, count the pieces and keep the largest count.

The picture below does this for the second example. Watch which rows are crossed out, and look for the cut they share.

<figure data-figure="every-cut"></figure>

It is correct, because no choice is skipped. But each extra value doubles the choices, so there are `2^(n-1)` of them. Each one costs up to O(n log n) to sort, which gives O(2^n · n log n) time. The pieces and the joined list take O(n) space.

Ten values make only 512 choices, so this passes here. At 25 values there would be over 16 million.

## Count the positions where the running maximum matches

In the picture above, every crossed row had the same bad cut. A place for a cut is good or bad on its own, whatever the other cuts are. So test each place once.

The picture below cuts one list in two places. The first cut leaves 0 on the wrong side. The second puts 0, 1 and 2 on the left, where they belong.

<figure data-figure="one-cut"></figure>

So a cut after position `i` is safe exactly when the values up to there are 0 to `i`. The largest of them is enough to tell:

- **It equals `i`.** The `i + 1` values are all different and none is above `i`. They can only be 0 to `i`.
- **It is larger than `i`.** That value belongs further right, and a cut would lock it on the left.

It can't be smaller, because `i + 1` different values starting from 0 must reach at least `i`.

Walk from the left and keep the largest value so far, called the running maximum or prefix maximum. Count a piece each time it equals the position.

In the picture below, the largest value so far is orange. While it sits outside the brace, a cut fails. Watch position 1: the value 1 is in its own place, but the 2 before it is not.

<figure data-figure="walk"></figure>

### Why this is the most pieces

All the safe cuts can be made together. Between two of them lie exactly the values that belong there, so each piece sorts into place. Every other cut would fail, so no answer can have one. The walk makes every cut that is allowed.

### Two near misses

- **Counting values already in their own place.** On `[2, 0, 1, 3]` only the 3 is, so this returns 1. The answer is 2: `[2, 0, 1]` and `[3]`.
- **Comparing before taking the new value.** On a sorted list, the largest value is then always one behind the position. This returns 0 for ten sorted values, but the answer is 10.

### Cost

The walk looks at each value once and does constant work, so the time is O(n). It keeps the largest value and the count, so the space is O(1).
