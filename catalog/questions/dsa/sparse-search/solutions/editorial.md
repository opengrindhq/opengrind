## Check every entry

The words are in order, but gaps of empty strings sit between them. The simplest way ignores both facts. Look at each entry from the front, and stop at the target.

An empty string never equals the target, so the gaps do no harm. The picture below walks the first example.

<figure data-figure="scan"></figure>

This is correct, and it takes O(n) time and O(1) space. But each step rules out one position. The words are sorted, so one comparison should tell us much more.

## Search with empties skipped

In a sorted array without gaps, we would use binary search. Look at the middle, compare it with the target, and rule out a whole side.

Here the middle may be empty. The picture below compares it anyway. Follow the green cell, which holds the target.

<figure data-figure="trusts-empty"></figure>

An empty string sorts before every word, so the code always takes it as "too early" and goes right. But the blank could sit anywhere. It says nothing about order.

A real word does. So when the middle is empty, step back to the nearest word before it, called `near` below, and compare that one. The cells in between are empty, so they can go too.

<figure data-figure="one-word"></figure>

We keep two positions, `lo` and `hi`, for the first and last cells still left. Each round looks at the middle, steps back to a word if it must, and crosses out a side. Step through the first example.

<figure data-figure="step-back"></figure>

Three comparisons are enough here. The scan needed six.

### When there is no word to step back to

Everything from `lo` to the middle may be empty. Then there is nothing to compare. But those cells can't hold the target, so cross them out and go right.

<figure data-figure="no-word"></figure>

### Why nothing is missed

Each round crosses out only two kinds of cell: empty ones, and words on the wrong side of the target. The target is neither. So if it is in the array, we reach it.

If it isn't, every cell ends up crossed out. The picture below looks for `fox` in the same words. In the third round, the step back stops at `lo`, because everything before it is already gone.

<figure data-figure="missing"></figure>

### Two traps

**Going left when no word is found.** On `example-3` the left part is all empty, and the only word is on the right. Moving `hi` there loses it, and the code returns -1 instead of 3.

**Stepping back with no limit.** On `example-3` the walk also runs off the front of the array. In Python, `words[-1]` is the last entry, `b`. The code matches it and returns -1. In other languages it is a read outside the array.

### Cost

Each round crosses out the middle and one whole side, which is at least half of what is left. So 10,000 entries need at most 14 rounds. With short gaps, each step back is short too, and the time is O(log n).

Long gaps cost more. If only the last entry is a word, we step over every blank before reaching it. The worst case is O(n), and never more, because each cell we step over is crossed out in the same round. No method can avoid it: in an array with one word, that word could be anywhere.

We store a few positions and one word, so space is O(1).
