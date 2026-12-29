## Fill the cups second by second

A second is best spent on two cups. But a pair needs two different kinds, so the order we choose can leave one kind with nothing to pair with.

Take two cups of each kind. Suppose we pair cold with warm for two seconds. Only the two hot cups are left, and they need a second each. That is 4 seconds, but 3 are enough.

So we should not let one kind pile up. Each second, fill a cup from the kind with the most cups left, and one from the next largest kind. If only one kind has cups left, fill just one. Count the seconds until every cup is full.

The picture below runs this on the fourth example. Watch the numbers at the top: the largest two always go down, so they stay close together. Each step fills one column of the timetable.

<figure data-figure="by-second"></figure>

Eight cups go in four pairs. The ninth has no partner, so it takes the fifth second.

### Cost

Each second fills at least one cup. For `n` cups in total, this is O(n) time. It keeps only three numbers and a few counters, so it is O(1) space. With at most 300 cups this is already fast. But we can find the answer without filling anything.

## Take the larger of the biggest amount and the rounded-up half total

Ask what stops us from finishing sooner. There are two limits.

- **One kind.** A second fills at most one cup of any kind. So the biggest kind needs as many seconds as it has cups.
- **All the cups.** A second fills at most two cups. So the total needs at least half that many seconds, rounded up when the total is odd.

We can't beat either limit, so the answer is at least the larger one. The picture below works out both for the same cups as before.

<figure data-figure="two-limits"></figure>

Here all the cups together set the time. When one kind has more cups than the other two together, that kind sets it instead. The next picture shows this on the second example.

<figure data-figure="one-big-kind"></figure>

### Why the larger limit is always reached

Fill from the two largest kinds each second, as before. The larger limit then drops by exactly one every second:

- **Two or more kinds left.** The total drops by two, so its limit drops by one. The biggest amount drops by one too, unless all three kinds are level. In that case, the limit from the total is the larger one, and it still drops.
- **One kind left.** Its own amount is the larger limit, and it drops by one.

So the cups run out after exactly that many seconds.

### The mistakes to avoid

Using only the total goes wrong when one kind dominates. On `amount = [7, 1, 0]` it gives 4, but seven cold cups need 7 seconds.

Rounding down loses the odd cup. On `amount = [1, 1, 1]` it gives 1, but the third cup needs a second one.

### Cost

There are always three amounts, so finding the biggest and the total takes the same few steps for any input. That is O(1) time and O(1) space.
