## Check every subarray

One long stretch with an equal gap hides many shorter parts, and every one of them counts. The hard part is counting them all without looking at each.

Start by looking at each. Take every start and every end at least two places later. Compare each gap inside with the first one, and count the subarray if they all match.

The picture below runs this on the first example. The grid has a cell for every part: row is the start, column is the end. Each step fills one cell.

<figure data-figure="every-part"></figure>

It is correct, because no part is skipped. But the same gaps are compared again and again. With 5,000 equal values, that is about 20 billion comparisons. The time is O(n³) and the space is O(1).

## Extend from each start while the gap holds

Two parts with the same start share most of their gaps. So fix a start, take its first gap, and move the end right one value at a time. Each value that keeps the gap makes one more part that counts.

At the first value that breaks the gap, stop. Any longer part from this start holds that broken gap too.

The picture below walks the fourth example, one start at a time. Watch the crossed-out cells: they are never checked.

<figure data-figure="stretch"></figure>

Each start is one walk to the right, so the time is O(n²) and the space is O(1). On a long equal stretch, every start still walks over the same values.

## Keep a running count of parts ending here

Now read the grid by column. Fix where a part ends, and ask how many parts that count end there. Call that number `run`.

When a value arrives with the same gap as before, two things happen:

- Every part that ended at the previous value can take in this one and still count.
- The last three values make one new part.

So `run` grows by exactly one, and no gap further back is looked at.

When the gap changes, every part ending here has at least three values, so it holds both the old gap and the new one. None counts, and `run` goes back to 0.

Add `run` to the total at each value. In the picture below, blue cells are the stretched parts and green cells are the new ones. Watch `run` climb to 3, then drop when 31 arrives.

<figure data-figure="ending-here"></figure>

The total is 1 + 2 + 3 + 0 + 1 = 7. Building each answer from the one before it like this is called dynamic programming. Here only the last answer is needed, so one variable is enough.

### Why nothing is missed

Every part has exactly one end, so it is counted once, when that end arrives. Take away the last value of a part with four or more values, and what is left still counts. So it was in the previous `run`, and stretching it finds the longer part.

The trap is forgetting to go back to 0. On `nums = [1, 2, 3, 5, 7]`, keeping the old `run` and adding it at every value returns 4, but the answer is 2.

### Cost

Each value from the third on takes a few subtractions and one comparison, so the time is O(n). Two counters are stored, so the space is O(1).
