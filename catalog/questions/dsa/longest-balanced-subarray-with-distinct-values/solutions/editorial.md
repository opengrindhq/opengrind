## Try every start

Two rules pull on the same run. The counts may even out only after many more pairs, so we want to keep going. But one repeated value spoils the run for good.

The simplest way is to try every start. Take in one pair at a time, counting the 0s, 1s and 2s, and remember the values taken so far. Each time the three counts are equal, note the length. When a value comes up again, stop: every longer run from this start holds both copies.

The picture below walks the fourth example, one start at a time. The grid has a cell for every run: the row is its start, the column its end. Each step fills one row, and the longest balanced run in it turns green.

<figure data-figure="every-window"></figure>

It is correct, because the only runs it skips hold a repeat. But when no value repeats, nothing stops a scan early. Then 100,000 pairs make about 5 billion runs. That is O(n²) time. The set of values takes O(n) space.

## Earliest start with the same gaps

Forget the values for a moment. Equal counts don't depend on how many of each we have seen, only on how far apart the counts are. So keep two gaps: 1s minus 0s, and 2s minus 0s.

Suppose two positions have the same gaps. Then between them the 0s, 1s and 2s all grew by the same amount, so the run between them is balanced. It works the other way too: a balanced run leaves both gaps as they were.

The picture below counts through the fourth example. Watch for a column whose two gaps have come up before.

<figure data-figure="same-gaps"></figure>

So file every start in a table, under the gaps before it. At each end, look up the starts with the same gaps. The earliest one gives the longest run.

Now bring the values back. When a value repeats, no run may hold both copies. So every start up to the earlier copy is ruled out, for this end and for all later ones. Keep one number, `low`, the lowest start still allowed.

A ruled-out start never comes back, so it can be dropped. Each list in the table is in order, so the ruled-out starts are always at its front. For each pair:

1. If its value was seen before, raise `low` to just past the last copy. Never lower it.
2. Update the counts and the two gaps, and get the list of starts with those gaps.
3. Drop starts from the front of the list while they are below `low`.
4. If a start is left, the first one gives the longest run ending here. Keep the best.
5. Add the position after this pair to the list, as a start for later runs.

The picture below runs this on the same example. Watch 50 come up for the second time: start 1 has the right gaps, but it is ruled out, so start 4 is used.

<figure data-figure="earliest-start"></figure>

The table is a hash map, and each list in it is a queue. A count kept from the front of the list, like these, is called a prefix count.

### Why nothing is missed

Take any end. A start with different gaps gives uneven counts. A start below `low` gives a run with a repeat. A later start with the same gaps gives a shorter run. So the first start left is the best for this end, and we check every end.

### Slips to avoid

`low` must never move back. In `[[0, 1], [1, 2], [2, 2], [0, 1]]`, the second 2 raises `low` to 2. Then the second 1 was last seen at position 0. Setting `low` to 1 would allow the run from 1 to 3, which holds 2 twice. The code would return 3, but the answer is 0.

One gap is not enough either. In `[[0, 1], [1, 2]]` the 0s and 1s are even, but there is no 2, so the answer is 0.

### Cost

Each start is added to one list once and dropped at most once. The lookups take constant time on average. So this is O(n) time. The lists hold at most `n + 1` starts and the last positions at most `n` values, so it is O(n) space.
