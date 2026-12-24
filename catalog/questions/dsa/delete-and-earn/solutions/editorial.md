## Try every set of values to keep

Every pick deletes other numbers. So a big number can cost more than it brings.

The picture below tries the tempting rule, biggest number first, on `[3, 2, 6, 2, 5, 2]`. Watch what the second pick deletes.

<figure data-figure="biggest-first"></figure>

No number is safe to pick just because it is big. The simplest correct way is to try everything.

Equal numbers never delete each other. So once we keep a value, we may as well pick every copy of it. That leaves one question: which values do we keep?

A set of values is allowed when no two of them are one apart. The next picture tries every set for the first example, `[5, 1, 1, 4]`. Watch for the crossed-out sets.

<figure data-figure="every-set"></figure>

This is correct, because every set is tried. But each extra value doubles the number of sets. With `d` different values that is O(2^d × d) time and O(d) space. There can be thousands of values, so it never finishes.

## Points by value, then a walk along the values

Values only fight with their direct neighbours: 3 fights with 2 and 4, and with nothing else. So we can decide them one at a time, in order.

First, give each value a box and add up its copies. In the code, box `v` is `points[v]`. The picture below fills the boxes for `[3, 2, 6, 2, 5, 2]`.

<figure data-figure="piles"></figure>

Now walk the values from 1 up to the biggest. At each value `v` there are two choices:

- **Skip it.** The best total stays what it was one value back.
- **Take it.** Value `v - 1` is ruled out, so its points go on top of the best total from two values back.

Keep the larger. In the picture below, watch the two arrows into each new total. The blue box is where the larger one came from.

<figure data-figure="walk"></figure>

Building each answer from smaller answers already worked out is called dynamic programming. This walk is the House Robber problem, with values in place of houses.

### Why nothing is missed

Each value is either taken or skipped, and there is no third way. Both arrows start at totals that are already the best for their values. So the larger of the two is the best here too.

The empty boxes matter. In `[2, 4]` both numbers can be picked, because box 3 stands between them. A walk over only the values in the list would treat 2 and 4 as neighbours. It returns 4, but the answer is 6.

Copies matter as well. Walking the ordered numbers one by one treats two equal numbers as neighbours. On `[2, 2, 3]` that returns 5, by picking a 2 and the 3. But the 3 deletes both 2s, so the answer is 4.

### Cost

Filling the boxes takes one pass over the `n` numbers. The walk visits each value up to the biggest, `V`, once. That is O(n + V) time.

The boxes take O(V) space. The walk itself keeps only two totals, the last two, which is why the older ones fade in the picture.
