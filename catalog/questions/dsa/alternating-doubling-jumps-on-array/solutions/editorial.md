## Check every index

The walk changes the array as it goes, and its direction flips every round. So we can't work out the rounds separately. We have to follow them in order.

One round needs three things: the current index `p`, the direction, and the value to look for, `target = 2 * a[p]`. The plainest way is to read the whole array and list every index that holds `target` on the round's side.

The list comes out in index order. On the left side, the nearest match is the last one in the list. On the right side, it is the first. Add `x` to the value we leave, move, and flip the direction.

The picture below runs this on the fourth example. Watch the grid fill: each round visits all six indices, even those on the wrong side.

<figure data-figure="every-index"></figure>

It is correct, but many of those visits are wasted. Half the array may be on the wrong side, and a match far away never beats a near one.

Each round takes O(n) time, and there are at most 25 rounds, as shown below. The copy and the list of matches take O(n) space.

## Scan each round

Start reading next to where we stand and move outward. Distances only grow, so the first match we meet is the nearest one. We can stop reading there.

This is a linear scan, a loop over the values one by one, run once each round. Following the rules step by step like this is called simulation.

The picture below runs it on the same example. Blank cells in the grid were never read. In the first round, the scan stops at index 2 and never sees the other 2 at index 0.

<figure data-figure="nearest-first"></figure>

Over the five rounds it reads 13 values. Checking every index visited 30.

### Why the walk ends

Look at the values we stand on: 1, 2, 4, 8, 16. We only ever move to double the current value, so this number doubles every round.

The array can't keep up. Each round adds `x` to one value, and `x` is at most a million. So by round 26, no value can be above 26 million. But after 25 doublings we would stand on at least 2^25, about 33 million. So there are never more than 25 rounds.

### The order that matters

Work out `target` before adding `x`. Take `arr = [2, 1]`, `start = 1` and `x = 1`. We stand on 1, so we look for 2 and find it.

If we add first, the 1 becomes 2 and we look for 4. Nothing matches, and the walk stops too early.

Add `x` only once a match is found. The last round finds none, so the value we end on stays as it is.

Search the changed copy, not the original. With `arr = [2, 1]`, `start = 1` and `x = 3`, the 1 becomes 4. Round 2 then looks for 4 and goes straight back to it.

### Cost

One round reads at most `n - 1` values, and there are at most 25 rounds. That is O(n) time in total, because 25 doesn't grow with `n`. The copy of the array takes O(n) space. Changing the input in place would bring the extra space down to O(1).
