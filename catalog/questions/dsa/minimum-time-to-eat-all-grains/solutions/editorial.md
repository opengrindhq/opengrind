## Binary search on the time, with a sweep

Many hens move at once, and any hen could eat any grain. Working out who eats what is hard, because the choice depends on how much time there is.

So turn the question round. Pick a number of seconds, and ask whether that is enough. The simplest solution tries 0 seconds, then 1, then 2, and stops at the first that works. It is correct, but the answer can be over a billion. We need a quick test for one time, and far fewer tests.

### Test one time

Sort the hens and the grains. Now look at the leftmost grain that nobody has eaten, and send the hens out from the left.

Each hen meets one of these cases:

- **The grain is too far to its right.** The hen can't eat anything that is left. Pass over it.
- **The grain is within reach on its right.** The hen walks right for all its time.
- **The grain is within reach on its left.** The hen must fetch it. A later hen starts further right, so it would have less time to spare.
- **The grain is too far to its left.** Every later hen is further away still. This time is too short.

A hen that goes left also wants to get as far right as it can. Say the grain is `d` to its left, and it has `t` seconds. It has two orders to choose from:

- Left first: it walks `d` there and `d` back, so it ends `t - 2d` past its start.
- Right first: it walks the right part twice, out and back, and then `d`. So it gets `(t - d) / 2` past its start, rounded down.

Neither order always wins, so take the larger. The picture below runs this on the fourth example, for each time the full solution tries. Compare the two rows under the line. The hen at 7 gets further by going left first when it has 5 seconds. With 4 seconds, it gets further by going right first.

<figure data-figure="one-time"></figure>

Getting as far right as possible is always safe. It leaves the fewest grains for the hens still to come. A choice like this, best for now and never regretted, is called greedy.

### Skip most of the times

If 5 seconds is enough, so is 6: the hens can make the same walks and then wait. If 4 is too short, so is 3. So one test settles a whole side.

Keep two times, `lo` and `hi`, with the answer always between them. `lo` starts at 0. For `hi`, send only the first hen: it walks to the first grain, then on to the last. That is always enough. Now test the middle time, `mid`.

- If it is enough, move `hi` onto `mid`, which may be the answer.
- If it is too short, move `lo` to `mid + 1`.

Watch the crosses in the picture below. They cover the times that never need a test.

<figure data-figure="halve-times"></figure>

When `lo` and `hi` meet, that time is enough and every shorter one is ruled out. Halving a range of possible answers like this is called binary search on the answer.

### Two traps

- **Only going left first.** On `one-way-trap`, a hen at 10 has grains at 0 and 11. Left first takes 10 + 10 + 1 = 21 seconds. Right first takes 1 + 1 + 10 = 12, which is the answer.
- **Stopping at a hen too far to the left.** It is no use, but a later hen may be close. On `hens-scattered`, stopping at the first such hen gives 5, but the answer is 1.

### Cost

Call the numbers of hens and grains `n` and `m`. Sorting takes O((n + m) log(n + m)) time. One test passes each hen and each grain once, so it is O(n + m). The range is at most 2 billion seconds, and halving it takes about 31 tests. The sorted copies take O(n + m) space.
