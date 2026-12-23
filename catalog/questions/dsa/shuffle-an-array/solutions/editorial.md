## Draw values from a pool, one at a time

Mixing an array up is easy. Making every order equally likely is not. Three values have 6 orders, and each must come up a sixth of the time.

Think of drawing names from a hat. Any name left in the hat is equally likely to come out next. So put a copy of the values in a pool, draw one at random, and add it to the answer. Repeat until the pool is empty.

The picture below shuffles the fourth example. Watch the brace: it marks the values that shift to close the gap.

<figure data-figure="draws"></figure>

Every order comes from exactly one run of draws. With six values, the first draw has 6 choices, the next has 5, and so on. That makes 6 × 5 × 4 × 3 × 2 × 1 = 720 runs, all equally likely, and one for each order.

The draws are right, but closing the gaps is wasted work. Each draw may shift the whole pool, so a shuffle takes O(n²) time, with O(n) space for the pool and the answer.

## Fill positions from the end with one swap each

The pool's own order doesn't matter, because we draw from it at random. So nothing needs to shift. One unplaced value can fill the gap.

There is a second saving. The pool shrinks by one as the answer grows by one, so both fit in one array. The pool sits at the front and the answer grows from the end.

At position `i`, the unplaced values are at positions 0 to `i`. Pick one of those positions at random, `j`, and swap the two values. The picked value is now final at `i`. The value that was at `i` takes the free spot at `j`, still in the pool.

The picture below runs this on the same example. The picked value is green, and the value that made room for it is orange. In the grid, watch the blue cells: each row has one fewer choice than the row below it.

<figure data-figure="fill-from-end"></figure>

This is the Fisher-Yates shuffle.

### Why it is fair

Each step is an even draw from the values left, exactly as with the pool. So all 720 runs of picks are equally likely, and each one ends in a different order.

Position `i` must be able to pick itself. Without that, no value could ever stay where it was, and some orders would never appear.

The tempting mistake is to pick from the whole array at every step. Three values then have 3 × 3 × 3 = 27 equally likely runs, shared among 6 orders. But 27 doesn't divide by 6. Some orders get 5 runs and others only 4. The test `even-three` shuffles 9,999 times and catches the difference.

A single swap of two different positions is worse. From three values it reaches only 3 of the 6 orders, and `fair-three` shows the others missing.

### Keep the original apart

`reset` needs the first order back, so keep two copies. A shuffle changes only the working copy, and `reset` copies the original over it. Both return a new list, so the caller can't change ours.

The picture below makes every call of the first example. Watch the original row: it never changes.

<figure data-figure="every-call"></figure>

The second shuffle could also start from an already shuffled copy. It would still be fair, because the picks don't depend on the starting order.

### Cost

A shuffle makes `n - 1` swaps and copies the result, so it takes O(n) time. `reset` copies `n` values, also O(n). The two copies take O(n) space.
