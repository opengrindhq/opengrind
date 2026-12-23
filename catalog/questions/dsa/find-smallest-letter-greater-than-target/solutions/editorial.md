## Scan from the start

The target may be in the list, once or many times, or not at all. Either way, we want the first letter past it.

The simplest way is to walk from the left and stop at the first letter after the target. The list is sorted, so no later letter is smaller. If the walk finds nothing, return the first letter in the list.

The picture below walks the fourth example, with `target = h`. The lower row holds every position the answer could be at, and one extra place for the wrap. Watch how many of them one look crosses out.

<figure data-figure="scan"></figure>

This is correct, because every letter before the stop was looked at. But each look rules out only one place, so 10,000 letters can take 10,000 looks. That is O(n) time and O(1) space.

The sorted order told us when to stop. It can also tell us which letters to skip.

## Binary search for the first greater letter

Ask one question of every letter: does it come after the target? The list is sorted, so the answers go from no to yes at most once, and never back. The picture below colours no orange and yes blue. We want the first blue letter.

<figure data-figure="one-change"></figure>

So one look settles a whole side. If a letter is orange, everything before it is orange. If it is blue, everything after it is blue.

That is why we look at the middle. Keep `low` and `high`, the first and last places still possible. If the middle letter is after the target, move `high` to the middle. If not, move `low` just past it. This is binary search, and the place it finds is called the upper bound of the target.

The picture below runs it on the same example. Compare its lower row with the scan's.

<figure data-figure="halve"></figure>

Three looks do the work of the scan's five.

### Why it's correct

An orange middle can't be the answer, so `low` goes past it. A blue middle may be the first blue, so `high` stops on it. In the picture, the first look lands on a `k` and keeps it. That turns out to be the answer.

So every letter before `low` is known to be orange, and every letter from `high` on is known to be blue. When the two meet, no letter is unknown, and `low` is at the first blue.

The loop always ends. The middle is rounded down, so it is always less than `high`. Whichever way a look goes, at least one place is crossed out.

### When no letter comes after the target

Then every letter is orange, and `low` ends one past the end of the list. That is why `high` starts at the length, not at the last index. The picture below looks for a letter after `z` in `[e, g, i, k, m]`.

<figure data-figure="wrap"></figure>

There is no letter at that place, so we take `low % length`, the remainder after dividing by the length. It turns the length into 0 and leaves every real index as it is. Without it, the code reads past the end of the list. The test `past-end-trap` catches that.

### The trap: the target itself

Sending an equal letter left, with `<` in place of `<=`, colours the target blue. The search then stops at the first copy of the target and returns it. On `equal-letter-trap`, which is `[b, d, d, r, t]` with `target = d`, it returns `d` instead of `r`.

### Cost

Each look removes about half of the places still possible. So 10,000 letters need at most 14 looks, which is O(log n) time. Only a few variables are stored, so space is O(1).
