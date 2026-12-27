## Shortest valid subarray per end, then greedy

A shipment can start anywhere and end anywhere. A long one is easy to make valid, but it uses up parcels that others need.

The direct way is to list every shipment, keep the valid ones, and look for the most that don't overlap. A row of 100,000 parcels has about 5 billion shipments, so we can't even list them.

### Fix the last parcel

Choose one parcel to be the last. The shipment is valid only if it reaches back to a heavier parcel. So the shortest valid one starts at the **nearest heavier parcel before it**.

**The insight:** every other valid shipment with the same last parcel starts earlier, so it contains the shortest one. Swapping it for the shortest one never causes an overlap. So each last parcel needs only one shipment.

Now go through the last parcels from left to right. Take a shipment whenever it starts after the last taken one ends.

The picture below does this on the second example. Watch each column of the grid. At most one cell turns green, and the rest can be crossed out for good.

<figure data-figure="pick-shipments"></figure>

### Why taking the first one is right

Of all the shipments that still fit, we take the one that ends first. Suppose the best plan starts with a different one. That one ends at the same place or later, so we can swap ours in, and it still doesn't touch the rest of the plan. The count stays the same, so taking ours loses nothing. The same argument then holds for the parcels that are left.

### Find the nearest heavier parcel quickly

Walking back from every parcel is slow. If all the weights are equal, each walk goes all the way to the start.

Instead, keep a stack of the positions that can still be the answer for some last parcel. When a new parcel arrives, take off every position on top that is no heavier than it. The new parcel is nearer to everything that follows, and at least as heavy, so those positions are never needed again. What is left on top is the nearest heavier parcel.

The weights on the stack always fall from bottom to top, so it is called a monotonic stack. The picture below shows it on the same row. Watch what gets crossed out when a 7 arrives.

<figure data-figure="nearest-heavier"></figure>

### Where it goes wrong

A shipment must end on a *strictly* lighter parcel. So an equal weight has to come off the stack too: the comparison is `<=`. The picture below shows the version with `<`, on four equal weights.

<figure data-figure="equal-weights"></figure>

The other slip is the overlap check. A shipment that starts at `last_end` shares that parcel with the one before it. On `[9, 8, 7, 6, 5, 4]`, a version that allows this returns 5. The right answer is 3.

### Cost

Each position goes on the stack once and comes off at most once, so the time is O(n). In a falling row nothing comes off, so the space is O(n).

### The stack can go

Look at the green cells again: each taken shipment is just two parcels. That is always so. Between a heavier parcel and a lighter last one, the weight must drop somewhere, from one parcel to the next. Those two neighbours are a valid shipment on their own, and it ends no later.

So you can compare neighbours only. When `weight[i - 1] > weight[i]`, count one and jump past both. Otherwise move on by one. That gives the same answer in O(n) time and O(1) space. The stack is still worth knowing, because it finds the nearest heavier parcel for every position, which many other questions need.
