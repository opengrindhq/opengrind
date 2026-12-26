## Try every deletion

Any number could be the one to delete, and nothing in the question says which.

The simplest way is to try them all. Delete each number in turn, and read what is left from the start. If every number there is bigger than the one before it, return `true`. If no deletion works, return `false`.

The picture below does this on the first example. Watch the red pair: the same two numbers spoil row after row.

<figure data-figure="every-removal"></figure>

It is correct, because no deletion is skipped. But there are `n` deletions, and each one copies and reads a list of `n - 1` numbers. That is O(n²) time and O(n) space. For 1,000 numbers it is about a million steps, which still fits the time limit. Most of that work is wasted, though.

## Walk once, then check what is left

Call two neighbours a break when the second is not bigger than the first. Read the list from the left and stop at the first break. That one pair rules out almost every deletion.

<figure data-figure="two-suspects"></figure>

Delete any number outside the pair, and its two numbers are still side by side. The break is still there. So only two deletions can work: the left number of the pair, or the right one.

The algorithm is:

1. Walk the list, comparing each number with the one before it.
2. If there is no break, return `true`. Any deletion works.
3. At the first break, check the whole list without the left number, then without the right one. Return `true` if either rises all the way.

The picture below runs it on the same list. Of the five rows, it reads one.

<figure data-figure="one-break"></figure>

### Why both choices are needed

The number in the way can be on either side of the break.

<figure data-figure="either-side"></figure>

Code that always deletes the right number returns `false` for `4, 1, 2, 3`. Code that always deletes the left one returns `false` for `2, 3, 1, 4`. Both answers should be `true`.

### Why counting breaks is not enough

It is tempting to count the breaks and allow one. The list below has a single break, and still no deletion fixes it.

<figure data-figure="both-fail"></figure>

A deletion puts two new neighbours side by side, and they have to rise too. That is why each check reads the number before the gap, not only the ones after it. It also reads to the end, so a second break further on is never missed.

### Equal numbers and short lists

Equal neighbours are a break, so the comparison is `>=`, not `>`. In `3, 3, 3`, every deletion leaves `3, 3`, and the answer is `false`.

With two numbers, deleting either leaves one number. The answer is always `true`.

### Cost

The walk reads each number at most once, and so does each of the two checks. That is at most three passes, so O(n) time. The checks skip a position instead of building a new list, so the extra space is O(1).
