## Scan from the front

The target may be in the list or missing from it. Those look like two different questions, but they have one answer.

If the target is there, every value before it is smaller. If it is missing, it goes right after all the smaller values. Either way, we want the first value that is not smaller than the target.

The simplest way is to walk from the front and stop at that value. If every value is smaller, return the length.

The picture below walks the fourth example, with target 14. The lower row holds every answer the question could have. Watch how many of them one look crosses out.

<figure data-figure="scan"></figure>

It is correct, because every value before the stop was checked. But each look rules out only one answer, so 10,000 values can take 10,000 looks. That is O(n) time and O(1) space. The question asks for O(log n).

## Binary search for the first value at least the target

Ask one question of every value: is it smaller than the target? The list is sorted, so the answers go from yes to no once, and never back. The picture below colours yes orange and no blue. We are looking for the first blue cell.

<figure data-figure="one-change"></figure>

So one look settles a whole side. That is why we look at the middle. Keep `lo` and `hi`, the first and last answers still possible. If the middle value is smaller than the target, move `lo` just past it. If not, move `hi` onto it.

This is binary search. The position it finds is called the lower bound of the target. The picture below runs it on the same example. Compare its lower row with the scan's.

<figure data-figure="halve"></figure>

Three looks do the work of the scan's six.

### Why the two moves differ

An orange middle can't be the answer, because the target goes after it. So `lo` moves past it. A blue middle may be the first blue, so `hi` stops on it.

### When the target is in the list

The code has no special case for a match. A value equal to the target is not smaller, so it is blue. The picture below looks for 4 in `[2, 4, 6, 8]`.

<figure data-figure="found"></figure>

You may return as soon as you see a match, since no value repeats. That is also correct. The one rule is shorter, and it still finds the first copy if values repeat.

### Why it's correct

Every value before `lo` is known to be smaller than the target. Every value from `hi` on is known not to be. When the two meet, no value is unknown, so `lo` is the first blue.

The loop always ends. The middle is rounded down, so it is less than `hi`. Each look crosses out at least one answer.

### The trap: one past the end

A list of 4 values has 5 possible answers, because the target can go after them all. So `hi` starts at the length. The picture below looks for 9 in `[2, 4, 6, 8]`.

<figure data-figure="past-end"></figure>

If `hi` started at the last index here, the search would return 3 instead of 4. The test `past-the-end` catches that.

### Cost

Each look removes about half of the answers still possible. So 10,000 values need at most 14 looks, which is O(log n) time. Only a few numbers are stored, so space is O(1).
