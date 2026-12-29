## Try every subset

Many different picks can add up to the target, and the first one you find may not be the longest.

The simplest way is to try them all. Each position is either picked or left out. Go through every combination, add up the picked values, and compare the total with the target. Among the ones that match, keep the most picks.

The picture below does this for `[3, 1, 2]` with target 3. Watch the two green rows.

<figure data-figure="choices"></figure>

The first green row picks only the 3. The second picks the 1 and the 2, which is longer. Stopping at the first match would give the wrong answer.

Nothing is skipped, so this is correct. But `n` positions give 2ⁿ combinations, and each takes up to `n` additions. That is O(2ⁿ · n) time, with O(n) space for the picks. Twenty positions already give about a million combinations, and we may have 1,000 positions.

## Best count for each total

Different picks often reach the same total. For the values still to come, only two things matter: the total so far and how many picks it took. If two picks have the same total, the longer one is always at least as good. So keep only the longest for each total. The target is at most 1,000, so there are few totals to keep.

Now add the values one at a time. For a value `x` and a total `s`, there are two choices:

- Leave `x` out. The count for `s` stays the same.
- Pick `x`. The values before it must make `s - x`, and the count is one more than theirs.

Keep the larger. If nothing makes `s - x`, the second choice isn't there. We mark such a total with -1, because 0 is a real count: picking nothing makes a total of 0.

The picture below runs this on `[2, 5, 1, 4, 3]` with target 6. The old row is copied down, and each arrow picks the new value. Watch the last box.

<figure data-figure="counts"></figure>

Total 6 first gets 2 picks, from 5 and 1. The last value improves it to 3, from 2, 1 and 3.

This is dynamic programming, and this form of it is called 0/1 knapsack: each value is used once or not at all.

### One row is enough

The new row reads only the old one. So we can keep a single row and update it in place, but then the order matters. The picture below uses `[2, 5]` with a target of 4, and shows the pass for the 2. It visits the totals from the target down.

<figure data-figure="down"></figure>

Every box it reads is for a smaller total, which this value hasn't touched yet. So the value is picked at most once.

The next picture goes from small to large instead.

<figure data-figure="up"></figure>

Total 4 reads a count that the same 2 has just made. The code returns 2, but the right answer is -1.

### Why it's correct

After each value, a box holds the most picks among the values so far that make its total. The best pick for `s` either leaves the new value out or uses it. We try both, and each reads a count that was already the best. After the last value, the target's box is the answer. If nothing makes the target, that box still says -1, which is what we must return.

### Cost

Each of the `n` values visits at most `target` totals, with constant work for each. That is O(n · target) time, at most a million steps here. One row of `target + 1` counts takes O(target) space.
