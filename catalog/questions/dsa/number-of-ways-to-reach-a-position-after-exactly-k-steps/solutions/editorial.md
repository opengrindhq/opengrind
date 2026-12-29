## Count the walks on each position

Every step can go two ways, so `k` steps make 2^k walks. With `k` up to 1,000, we can't list them.

But many walks stand on the same position after the same number of steps. From there, they all have the same choices. So we don't need their routes, only how many there are.

Keep one row of counts for each step taken. Before any step, one walk stands on the start. A walk reaches a position from the one on its left or the one on its right. So each count is the sum of those two counts in the row above.

The picture below goes from 6 to 7 in 5 steps. Watch the green cell, the end: it adds the blue and orange cells above it.

<figure data-figure="position-counts"></figure>

This is dynamic programming: each answer is built from smaller ones already worked out. The table is only `2k + 1` columns wide, since `k` steps go no further than `k` away. An end outside it has no walks, so check that first.

There are `k` rows of at most `k + 1` filled cells, so the time is O(k²). The table takes O(k²) space. Keeping only the last row would cut that to O(k).

## Choose which steps go towards the end

The table counts walks to every position, and we need only one. Look at what decides the finish. Call a step towards the end a towards-step, and the others away-steps. The picture below lists every way to split 5 steps. Watch the last column: each row finishes two places further on.

<figure data-figure="finishes"></figure>

Let `gap` be the distance from start to end. The two kinds of step add up to `k`, and their difference must be `gap`. So twice the towards-steps is `k + gap`, and `towards = (k + gap) / 2`. For the walks above, that is (5 + 1) / 2 = 3. When the end is on the left, towards just means left.

Two cases have no walk, so the answer is 0:

- `gap` is more than `k`: the end is too far.
- `k - gap` is odd: every finish is two places from the next, and the end falls between them.

Otherwise every walk we count has exactly `towards` towards-steps. Only their places among the `k` steps differ. So the question becomes: in how many ways can we choose those places?

Place them one at a time. The first has 5 free steps, the next 4, the last 3. That makes 60 placements, but it counts each walk more than once.

<figure data-figure="same-walk"></figure>

So divide the placements by the orders. The code keeps both products: `num` for the placements and `den` for the orders.

<figure data-figure="place-steps"></figure>

The number of ways to choose `t` things out of `k` is the binomial coefficient C(k, t). The 10 here is C(5, 3), the same 10 the table found.

### Dividing after the modulo

`num` gets huge, so we keep only its remainder modulo 10^9 + 7. A remainder can't be divided the plain way. Going from 1 to 3 in 30 steps, plain division gives 0, but the answer is 145,422,675.

Instead, multiply by the modular inverse of `den`: the number that gives 1 when multiplied by `den`, modulo 10^9 + 7. Multiplying by it undoes multiplying by `den`. Because 10^9 + 7 is prime, the inverse is `den` to the power 10^9 + 5. This is Fermat's little theorem. Repeated squaring finds that power in about 30 rounds.

### The trap

Leave out the odd check, and the division by two rounds down in silence. From 5 to 2 in 4 steps, `(4 + 3) / 2` rounds down to 3 and the code answers 4. But 3 towards and 1 away finish only 2 places along, not 3. The right answer is 0.

### Cost

The loop runs `towards` times, at most `k`, and the inverse takes a fixed number of rounds. That is O(k) time. A few numbers are kept, so it is O(1) space.
