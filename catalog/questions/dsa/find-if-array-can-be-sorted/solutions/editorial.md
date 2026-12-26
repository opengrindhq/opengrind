## Keep swapping while allowed

The hard part is that a number out of place may have no legal way home. A swap needs two neighbours with the same count of set bits. So we can't just sort and compare.

The simplest way is to do what the rule says. Scan the neighbours from left to right. When a pair is in the wrong order and the counts match, swap it. Repeat until a whole scan makes no swap, then check whether the array is ascending.

The picture below does this on the second example, `[13, 7, 1]`. Watch the brace: it gives the two counts of each pair.

<figure data-figure="scan"></figure>

The 7 gets past the 13, but the 1 never does.

One scan is not always enough. The next picture uses `[16, 4, 1]`, where every number has one set bit. Each step is a whole scan. Watch how far the 1 moves each time.

<figure data-figure="rescan"></figure>

This is correct. When the scans stop, no two neighbours with equal counts are in the wrong order. So every stretch of equal counts is ascending, and swaps can't improve it.

The cost is the repeated scans. A number may need to move `n - 1` places left, one place per scan. That is up to `n` scans of about `n` pairs: O(n²) time. The copy of the array takes O(n) space.

## One run at a time

Look at what a swap leaves alone. It swaps two numbers with equal counts, so the counts from left to right never change. A number can only move among neighbours that share its count.

Call such a stretch a run. A run is as long as possible: the count changes at each end. Two facts follow:

- No number ever leaves its run, because leaving means swapping with a different count.
- Inside a run every swap is allowed, so any order can be reached.

So we don't need to simulate swaps. Take each run, sort it, and write it back in the same positions. The picture below does this on the first example, `[6, 5, 8, 9]`. Watch the 9: its count is 2, like the 6 and the 5, but the 8 keeps it apart.

<figure data-figure="runs"></figure>

Then read the result once. If it never falls, the answer is `true`.

### Why nothing is missed

An ascending array has every run ascending. Only one arrangement has that, and it is the one we built. So if it still falls where two runs meet, no sequence of swaps can help. In the second example the runs become `7, 13` and `1`, and 13 before 1 is that fall.

The tempting mistake is to gather equal counts from the whole array. The picture below tries it on `[4, 3, 2]`.

<figure data-figure="jump"></figure>

Another slip is to compare the number of binary digits. In `[3, 2]` both numbers have two digits, but 3 has two set bits and 2 has one. They can't swap, so the answer is `false`.

### Cost

Finding the runs reads each number a constant number of times. Sorting them takes O(n log n) time in total, at worst when the whole array is one run. The result takes O(n) space.

With at most 100 numbers, both approaches are fast enough. What this one saves is the repeated scans.
