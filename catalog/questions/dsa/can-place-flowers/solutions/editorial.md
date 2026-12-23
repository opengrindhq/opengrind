## Scan and plant when both sides are free

An empty plot is not always a free one. A flower on either side shuts it, and every flower we plant shuts more plots. So the order we plant in seems to matter.

The slow way is to try every set of empty plots, and keep the largest set where no two flowers touch. A row of `k` empty plots has `2^k` sets, far too many for 20,000 plots.

We don't need to try them. Walk from the left to the first plot that has room, and take any plan that leaves it empty. Moving that plan's first flower back to this plot keeps the plan valid. The flower lands where nothing touches it, and it moves away from the flowers after it.

<figure data-figure="plant-early"></figure>

So planting in the first free plot never costs a flower. Here it even opens room for a third. After planting, the same argument holds for the rest of the row. Taking the first choice that is safe, and never undoing it, is called a greedy algorithm.

The scan visits each plot once and plants when three things hold:

- The plot itself is empty.
- The plot before it has no flower, old or new.
- The plot after it has no flower. Only an old one could be there, because we haven't planted that far.

The ground past either end counts as empty.

The picture below runs this on the first example. Watch the arrows: each one shows which flower shuts a plot.

<figure data-figure="scan"></figure>

The code doesn't change the row. It keeps one flag, `prev_taken`, for whether the plot just passed holds a flower now. Planting sets the flag, and so does walking past an old flower. An empty plot left empty clears it.

At the end, `planted` is the most flowers the row can take. Any smaller number fits too, so the answer is `planted >= n`.

### Look both ways

It is easy to check only the plot before. The flag covers that side, so the scan seems complete. The picture below runs that mistake on `flowerbed = [0, 1, 0]` with `n = 1`.

<figure data-figure="one-side"></figure>

The ends are the other trap. On `flowerbed = [0, 0]` with `n = 1`, code that treats the ground past the row as taken plants nothing. The answer is `true`.

### Cost

Each plot is visited once with constant work, so this is O(n) time, where n is the length of the row. The scan keeps a count and a flag, so it is O(1) space.
