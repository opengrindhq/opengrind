## Test one side at a time

A tall height is easy to spot, but tall is not the same as a peak. In `[2, 6, 3, 5, 7, 7, 4]` the 7s are the tallest, and neither is a peak. They stand side by side, so neither is taller than the other.

A peak has to pass two tests: taller than the position before it, and taller than the one after it. The plainest way is to run one test at a time.

The first pass walks the middle positions and tests the left side only. It skips the two ends, which are never peaks. The picture below shows which positions survive.

<figure data-figure="left-test"></figure>

A position that fails here can never be a peak, whatever stands on its right. So the second pass only walks the positions that were kept, and tests their right side.

<figure data-figure="right-test"></figure>

What passes both tests is exactly the peaks. Each pass is O(n) time. But the list between the passes can hold almost every position, as it does when the heights only rise. That is O(n) extra space.

## Compare each middle position with its neighbours

Both tests for a position need only the heights right beside it. Nothing further away matters, and nothing found later can change the result. So there is no reason to keep a list and come back.

Run both tests in the same visit. Walk from the second position to the second last, and keep a position when it is strictly taller than both neighbours. This is a linear scan: one pass, settling each position as you reach it.

The picture below runs it on the same heights. Watch the two grey cells: they are all the walk looks at besides the height at `i`.

<figure data-figure="one-walk"></figure>

Position 1 is the only peak. Of the four others, two have a taller neighbour and two are tied with one.

### Why it is correct

The walk visits every position that could be a peak, because only the two ends are left out. At each one it runs the definition of a peak, no more and no less. So it misses none and adds none.

Starting at 1 and stopping one before the end does a second job. Every position visited has a neighbour on each side, so the code never reads outside the list.

### The trap: ties

Both comparisons must be strict. The picture below uses "at least as tall" on `[3, 5, 5, 5, 2]`, which has no peak.

<figure data-figure="tie-trap"></figure>

It returns `[1, 2, 3]`, when the right answer is an empty list. Changing only one of the two comparisons to `>=` is wrong too: it lets in one end of the flat top.

### Cost

There are `n - 2` middle positions, and each takes at most two comparisons. That is O(n) time. Besides the answer itself, only a few variables are kept, so the extra space is O(1).

We can't do better than O(n) here. Any middle height left unread could be a peak.
