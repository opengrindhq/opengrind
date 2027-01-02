## Reread each range

One query is easy. The trouble is that there may be thousands, their ranges overlap, and the numbers change in between.

Start with the plain way: run the operations in order. An update writes one cell. A query puts every value of its range into a set. A set keeps each value once, so its size is the answer.

The picture below runs the fourth example, one operation a step. Watch how often the same columns turn blue.

<figure data-figure="reread"></figure>

It is correct, because each query reads the list exactly as it stands at that moment. But 200,000 queries over 30,000 positions can mean 6 billion reads. The time is O(n × q), with O(n + q) space for the list, the set and the answers.

## Moving window with time

Two queries often share most of their range. So keep what was counted for the last query, and change only what differs.

### One change is cheap

Keep a window: the stretch of the list counted so far. Beside it, keep a tally of how many times each value is in the window.

When a value comes in and its tally was 0, the count of different values grows by one. When a value goes out and its tally falls to 0, the count drops by one. Otherwise only the tally changes. An update inside the window is one value out and one in.

The picture below runs the first example. Watch the tally, and when the count stays still.

<figure data-figure="one-step"></figure>

### Updates can be undone

All the operations are known at the start, so we may answer the queries in any order and put the answers back in place. But each query must see only the updates asked before it. So we need to go back as well as forward.

When an update writes its value, let it keep the old one. Swapping again puts the old value back. Updates are always done in order and undone in reverse order.

The picture below shows only the updates on the fourth example. Watch the value each update holds.

<figure data-figure="swap"></figure>

### The order that keeps steps few

We now have three things to move: the left end, the right end and the number of updates done. In a bad order, they jump across the whole list on every query.

So cut the positions into blocks. Sort the queries by the block of the left end, then the block of the right end, then how many updates came before. Within one pair of blocks, each end stays inside its block, and the updates only go forward.

<figure data-figure="order"></figure>

As asked, the two ends would take 32 steps here. Sorted, they take 15. The updates take 6 steps, up from 2. That is the trade: a few more update steps for far fewer window steps.

This is Mo's algorithm with updates.

### Why it's correct

Before each answer, the window ends at `l` and `r`, and exactly the first `t` updates are done. Every single step keeps the tally true. So the count is right in any order, and sorting only changes the speed.

The easy mistake is to write an update into the list and leave the tally alone. On `limit-swap`, the window already covers the changed cell when the second update comes. The answer should go from 1 to 2, but the stale tally still says 1.

### Cost

Take blocks of about n^(2/3) positions. Each query then moves an end by about one block, which is O(q × n^(2/3)) in all. There are at most about n^(1/3) × n^(1/3) = n^(2/3) pairs of blocks, and each pair runs through the updates once.

With sorting, the time is O((n + q) × n^(2/3) + q log q). Smaller blocks would save window steps, but add pairs, and so more update steps.

The space is O(n + q + V), where V is the largest value. The tally has a slot for every value up to V.
