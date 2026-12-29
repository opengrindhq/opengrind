Two choices are tangled together here: which capacities to choose, and how to split the budget between them. The best group depends on the raises, and the best raises depend on the group. So we need an easier question to ask.

## Try every target, from the top down

Turn the question round. Fix a **target**, and ask what it costs for `deployment_size` capacities to have all of its bits. If every chosen number has those bits, their AND has them too, so it is at least the target.

Now each capacity can be priced on its own. Find its cheapest raise, the smallest number at or above it that has every bit of the target. Then add up the `deployment_size` smallest costs. If the total fits the budget, the target can be reached.

Adding the missing bits is not always the cheapest raise. Take 5, which is 101 in binary, and target 6, which is 110. Adding the missing 2 gives 7. But 6 itself is closer, because the 1 can go once the 2 turns on.

When a number grows, look at the leftmost place that changes. It goes from zero to one. Places to its left stay the same, and places to its right are free. So the cheapest raise does three things:

- It turns on a zero as far right as it can.
- It keeps everything to the left, which must already have the target's bits there.
- It copies the target to the right, the smallest ending that works.

The picture below prices targets 8, 7 and 6 on `capacities = [5, 2, 7]`, with 2 to choose and a budget of 1. Watch which place turns on.

<figure data-figure="cheapest-raise"></figure>

No raise can lift a number past the largest capacity plus the budget. Start there and count down. The first target that fits is the answer, because every larger one has failed. The next picture does this for `[5, 8, 3, 6]`, with 3 to choose and a budget of 4.

<figure data-figure="every-target"></figure>

The cheapest group changes on the way. For target 8 it includes the 8. For target 7 it leaves the 8 out, because 8 would have to grow to 15. So the group must be chosen again for each target.

### Cost

One target takes a cost for each capacity and a sort, O(n log n). The space is O(n) for the costs. But the largest capacity plus the budget can be 2 billion, and so can the number of targets. That is O((max + budget) · n log n) time, far too slow.

## Build the answer one bit at a time

Pricing one target is quick. The waste is in pricing so many. **A bit is worth more than all the bits below it together:** 8 is more than 4 + 2 + 1. So having the highest bit we can afford matters more than anything below it.

Go through the bits from the top. Add each one to the bits kept so far, and price that target.

- If it fits, keep the bit. Every number without it is smaller.
- If it doesn't, leave the bit out for good. Any number that has it, along with the bits kept so far, needs all of this target's bits and maybe more. It costs at least as much.

Either way, one price rules out half of the targets left. The picture below runs this on the same board. Counting down took seven tests. Here four are enough, once the bits no raise can reach are gone.

<figure data-figure="one-test-per-bit"></figure>

Taking the best bit now and never going back is a greedy algorithm. It is safe because a kept bit beats everything below it, and a bit left out was never affordable.

### Every test starts fresh

Keeping a bit doesn't raise anything. Each test prices the original capacities against the whole budget. If the code writes the raises into the list and still offers the full budget to the next bit, it spends the budget twice. On `[5, 2, 7]` with a budget of 1, that returns 7. The right answer is 6.

The first test, for the bit worth 2^30, can add up to about 2^41 over 2,000 capacities. Keep the total in a 64-bit number.

### Cost

There are 31 bits, because the answer can be as large as 2 billion. Each one prices `n` capacities and sorts the costs. That is O(31 · n log n) time and O(n) space. Finding one cheapest raise tries at most 31 places, which is a fixed limit.
