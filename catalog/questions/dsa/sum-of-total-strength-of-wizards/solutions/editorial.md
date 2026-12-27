## Try every run

One run is easy to score. But a run's weakest wizard and its sum both change as it grows, and there is a run for every start and every end.

The simplest way is to visit them all. Fix a start and take in one wizard at a time. Each new wizard adds to the sum, and lowers the weakest strength only if it is weaker.

The picture below does this on the fourth example. Each cell of a grid is one run: the row is its start, the column its end.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But 100,000 wizards make about 5 billion runs. That is O(n²) time and O(1) space, which is too slow.

## Count each wizard's runs with a stack

Look at the finished grid of weakest strengths. The 2 fills six cells, and they form a block. **A wizard stays the weakest until the run meets someone weaker.** So any start in its reach goes with any end in its reach.

Every score in that block is 2 times a sum. So we need two things for each wizard: where its block stops, and what the sums inside it add up to.

### Find the stops

The left stop is the nearest weaker wizard. The right stop is the nearest weaker or equal one. Keep a stack of the wizards still waiting for a right stop.

When a wizard arrives, pop everyone who is not weaker: the new wizard is their right stop. Whoever is left on top is the new wizard's left stop.

<figure data-figure="stops"></figure>

The strengths on the stack always rise from bottom to top, so this is called a monotonic stack.

### Add up a whole block

Let a running total be the sum of the first few wizards. The sum of a run is the running total at its end, minus the one before its start. The picture below takes the block of the 2 apart this way.

<figure data-figure="block-sum"></figure>

Each end is used once for every start, and each start once for every end. So the block's sums add up to `starts × (totals at its ends) − ends × (totals before its starts)`.

Both brackets are sums of neighbouring running totals. Adding up the running totals the same way gives each of them in one subtraction. The two rows are called prefix sums, and prefix sums of prefix sums.

<figure data-figure="slice-sums"></figure>

### Put it together

Now each wizard settles its block with a few sums. Watch the grid fill block by block, not cell by cell.

<figure data-figure="add-blocks"></figure>

### Why every run is counted once

Take any run and the rightmost of its weakest wizards. Nobody before it in the run is weaker, and nobody after it is weaker or equal. So the run lies between that wizard's stops, and no other wizard in the run can claim it.

Ties must stop exactly one side. On `strength = [4, 4, 4]` the answer is 160:

- **Ties stop neither side.** Every tied wizard claims the run, and the code returns 320.
- **Ties stop both sides.** Nobody claims the run, and the code returns 48.

### Cost

Each wizard is pushed once and popped at most once, and each block takes constant work. So this is O(n) time. The two rows of sums, the stops and the stack take O(n) space.

The numbers need care outside Python. Reduce every sum modulo 10^9 + 7. A later remainder can be smaller than an earlier one, so add the modulus back after a subtraction. In C++ and Java use 64-bit integers for the products. In JavaScript the last product needs `BigInt`.
