## Add back from each end

Many subarrays can sum to `target`, and they can overlap. Picking one may block others. So which ones do we pick?

Take the match that finishes first. Any match that overlaps it finishes at the same place or later, so it also uses that last position. That means at most one subarray from the whole overlapping group can ever be picked. The one that finishes first leaves the most numbers for later picks.

To find it, go through the ends from left to right. From each end, add numbers going back, and stop at the first sum equal to `target`. After a pick, never go back past its end.

The picture below runs this on `nums = [1, 1, 2, 1, -2, 5]` with `target = 3`. The grid has a cell for every subarray: the row is its start, the column its end. Watch what the first pick crosses out.

<figure data-figure="first-to-finish"></figure>

Four subarrays here sum to 3. One of them, positions 0 to 4, starts before all the others. Picking it would use five of the six numbers, and the count would stop at 1.

This is a greedy choice: we take the best-looking option now and never undo it. It is safe because of a swap. Take any best set of picks, and replace its first subarray with the match that finishes first. Nothing new overlaps, and the count is the same. Then do the same with the next pick.

If few subarrays match, each end adds back a long way. For 100,000 numbers that can be 5 billion additions. It is O(n²) time and O(1) space, which is too slow.

## Look up the running totals since the last pick

The picks are right. Only the adding back is slow, so we need to know in one step whether a match ends here.

Keep one running total from the front of the list. In our example it goes 1, 2, 4, 5, 3, 8. The numbers 1 and 2 at positions 1 and 2 take it from 1 to 4, so they sum to 4 − 1 = 3.

So a match ends here exactly when some earlier total was the current total minus `target`. Keep the earlier totals in a set, and that is one look. For each number:

1. Add it to the running total.
2. Work out the total needed: the running total minus `target`.
3. If the set has it, count one pick and clear the set.
4. Put the running total in the set.

Clearing is what keeps picks apart. Every total in the set was a place a subarray could start after. Once we pick, all of those are too far back. Only the total at the end of the pick is still allowed.

The picture below runs this on the same list. Each row is now labelled with the total before its start. Watch the two red cells: they sum to 3, but their totals have left the set.

<figure data-figure="one-look"></figure>

A running total like this is called a prefix sum. The set is a hash set.

### Why the set must be cleared

The picture below shows the same run with a set that is never cleared.

<figure data-figure="never-cleared"></figure>

It returns 4, but only 2 subarrays fit together. The old totals let a new subarray reach back over one already picked.

Two smaller details matter as well:

- **The set starts with 0.** That is the total before any number. Without it, a match that begins at position 0 is missed.
- **Look first, then add the new total.** When `target` is 0, the total needed is the current one. Adding it first would count an empty subarray.

### Cost

Each number costs one look and one addition to the set, constant time on average. The set can also be cleared, but each total is removed at most once. So this is O(n) time. With no picks, the set grows to `n + 1` totals, so it is O(n) space.
