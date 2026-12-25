## Track every reachable count

Checking a finished bracket string is a count. Add one for `(`, take one away for `)`. The string is valid if this open count never drops below zero and ends at zero. Here a free bracket can go either way, so we don't know which count to follow.

Trying every choice would double the work at each free bracket. But two choices that leave the same open count face the same brackets from there on. So we only need the set of counts that some choice can reach.

A locked bracket moves every count one way. A free bracket sends each count both ways. A count below zero means a `)` closed nothing, so we drop it. At the end, the answer is true if zero is in the set.

The picture below does this for `))((`, where only the middle two brackets are locked.

<figure data-figure="every-count"></figure>

No choice is skipped, so the answer is right. But the set can grow to about half as many counts as brackets read, and every bracket updates all of them. That is O(n²) time and O(n) space. For 100,000 free brackets, that is about five billion updates.

## One pass with two counts

Look at the last row of that picture. Zero and two are reachable, and one is not, because each bracket moves the count by exactly one. After an even number of brackets the count is even, and after an odd number it is odd. Leave out the counts a row can't hold, dotted in the picture, and the set never has a gap. So its two ends say everything:

- `low` is the fewest brackets that can be open.
- `high` is the most.

A locked bracket moves both ends the same way. A free bracket takes one from `low` and adds one to `high`. If `low` drops below zero, put it back to 0.

Watch the first step below. `low` goes back to 0, but 0 is a dotted cell: the count is odd there.

<figure data-figure="two-ends"></figure>

### Why it never misses

After every bracket, the reachable counts are exactly the blue cells without a dot. A locked bracket slides the block. A free one widens it by one on each side. Raising `low` from -1 to 0 removes only a count that has already failed.

So why can we trust `low` at the end? The length is even, so 0 has no dot in the last row. If `low` is 0, then 0 is reachable. An odd length could end with `low` at 0 on a dotted cell, so the code rejects odd lengths first. A single free bracket, `lone-bracket`, catches code that forgets.

### Two ways to fail

The walk can end with `low` above zero. Every choice leaves a bracket open, as in `((` with both locked.

<figure data-figure="still-open"></figure>

Or `high` drops below zero. Then no choice is left, and we stop at once. The picture below shows it on `))((`, all locked, and what counting alone would say.

<figure data-figure="wrong-order"></figure>

That string is the test `order-trap`. Tracking only `high` fails on `free-pair`, two free brackets: `high` ends at 2, yet `()` is valid.

### Cost

Each bracket changes two numbers, so the time is O(n) and the space is O(1). This is a greedy method: one pass, and it never goes back to change a choice.
