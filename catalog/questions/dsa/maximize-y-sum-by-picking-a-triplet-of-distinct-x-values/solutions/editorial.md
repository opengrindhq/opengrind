## Try every three positions

The three largest y-values may not be allowed together, because two of them can share an x-value. So we need the largest sum among the choices that are allowed.

The simplest way is to try them all. Take every choice of three positions, skip it if two x-values match, and keep the largest sum.

The picture below does this on the first example. Watch the crossed-out choices: some have sums above the answer, but each repeats an x-value.

<figure data-figure="every-triple"></figure>

It is correct, because no choice is skipped without a check. Start the best sum at "none yet", not at 0 or -1. In `min-triple-negative` the only real sum is -15, and a start of -1 would hide it.

Five positions make ten choices. But 100,000 positions make more than 166 trillion. That is O(n³) time and O(1) space, which is far too slow.

## Best y for each x

Most of those choices never had a chance. Say x = 4 appears with y = 3 and again with y = 5. We can use only one of them, and 5 is always the better one. Swapping 3 for 5 raises the sum, and the x-value stays the same, so the choice is still allowed.

So each x-value needs only its largest y. We keep these in a hash map, which finds the y stored for an x-value in one step on average.

The picture below runs this on the fourth example. Each step compares a y with the one kept for the same x. The smaller one is crossed out and never looked at again.

<figure data-figure="one-per-x"></figure>

Now the rule about different x-values takes care of itself. Every y in the map belongs to a different x, so any three of them are allowed. We sort the kept y-values and add the first three.

<figure data-figure="pick-three"></figure>

If the map has fewer than three entries, there is no allowed choice, so return -1.

### Why nothing is missed

Take any allowed choice. Replace each y with the largest y of its x-value. The sum can't go down, and the three x-values are still different. So some best choice uses only kept y-values, and among those the three largest win.

Two near misses fail here:

- Keeping the first y seen for each x gives 10 on `best-inside-dupes`, where the answer is 20.
- Adding the three largest y-values of the whole list gives 297 on `top-three-y-trap`. All three have x = 1, and the answer is 109.

### Cost

Filling the map is one pass, O(n) on average. Sorting the kept y-values takes O(n log n) when every x-value is different, and that is the total. The map and the sorted list hold at most one y for each x-value, so the space is O(n).

The sort does more than we need. One pass that remembers the three largest values finds them in O(n).
