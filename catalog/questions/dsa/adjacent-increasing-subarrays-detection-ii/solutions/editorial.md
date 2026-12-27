## Check every pair of side-by-side blocks

One rising block is easy to spot. Here we need two of the same length, touching each other, and we know neither the start nor the length.

The simplest way is to try everything. Pick a start `a` and a length `k`, read both blocks, and check that each number is larger than the one before it. Keep the largest `k` that passes.

The picture below does this on `[1, 3, 5, 2, 4, 6, 0]`. Each step takes one start. Watch where blue meets orange.

<figure data-figure="every-start"></figure>

It is correct, because no pair is skipped. But there are up to `n` starts, up to `n / 2` lengths, and up to `n` numbers to read for each pair. That is O(n³) time and O(1) space. A list of 200,000 numbers has about 10 billion pairs, before reading a single block.

## Try every cut between two neighbours

In the picture, three starts met at the same place. Call the place where two blocks meet a **cut**. There are only `n - 1` cuts, so let us choose the cut first, instead of the start and the length.

Hold one cut still, and let both blocks grow away from it. The left block grows until it reaches a step that doesn't rise. So does the right one. A group of neighbours that rises at every step is called a **run**. So two lengths matter at a cut: the run that ends just before it, and the run that starts just after it.

**The largest `k` at a cut is the smaller of those two lengths.**

### Measure both sides

We need both lengths at every cut, without reading any run twice. Each length comes from its neighbour's. A larger number joins the run before it, so the length grows by 1. An equal or smaller one starts again at 1.

<figure data-figure="left-lengths"></figure>

For the runs that start at each number, do the same from right to left.

<figure data-figure="right-lengths"></figure>

### Try the cuts

Now each cut needs two lookups. The picture below tries all six on the same list.

<figure data-figure="cut-between-runs"></figure>

The best cut is at the fall from 5 to 2. That fall does no harm, because each block only has to rise on its own.

### Why nothing is missed

Take any two blocks that work. They meet at some cut, and we try every cut. The left block rises up to that cut, so it fits inside the run ending there. The right block fits inside the run starting there. So `k` is never more than the smaller length. And blocks of exactly that length do work, because a part of a run still rises.

### The traps

**Returning the longest run.** One run can hold both blocks, but they have to share it. In `[5, 1, 2, 9, 10, 4]` the longest run has 4 numbers, and the answer is 2.

<figure data-figure="cut-long-run"></figure>

**Letting equal numbers through.** With `<=` in place of `<`, a run goes on where nothing rises. The picture below runs that slip on six fours.

<figure data-figure="equal-let-through"></figure>

The answer is never less than 1. The list has at least two numbers, and a single number always counts as a block.

### Cost

There are three passes over the list, each with constant work for every number. That is O(n) time. The two lists of lengths hold one entry for each number, so the extra space is O(n).
