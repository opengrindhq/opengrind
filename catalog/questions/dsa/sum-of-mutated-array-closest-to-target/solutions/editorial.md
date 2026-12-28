## Try every cap

Any value can be the answer, even one that isn't in the list. The list doesn't tell us directly where the total will land.

So try them all. A value acts as a cap: no number may stay above it. For each cap, add up the smaller of each number and the cap. That is the new total.

Two facts keep this finite. A cap of 0 is the lowest allowed. A cap above the largest number replaces nothing, so it gives the same total as the largest number itself. The smaller one wins that tie, so we can stop at the largest number.

The picture below tries every cap on the fourth example. Count the blue dots: they are the new total. Watch the bottom row, the distance to 17. It shrinks, then grows.

<figure data-figure="try-each"></figure>

Going from small to large settles ties too. A later cap replaces the best only when it is strictly closer.

With 10,000 numbers up to 100,000, this makes a billion additions. For `n` numbers, that is O(n × max) time, where max is the largest number, and O(1) space.

## Binary search on the cap

Raising the cap never lowers a number, so the total never goes down. The totals therefore pass the target only once. The picture below puts them side by side.

<figure data-figure="crossing"></figure>

Only two caps can be closest: the first one whose total reaches the target, and the one just below it. Every smaller cap falls further short. Every larger cap is at least as far above, and it loses a tie.

So first find the cap where the total reaches the target. Keep a range from `low` to `high` that always holds it, and total the middle cap, `mid`.

- If the total falls short, `mid` and every smaller cap fall short. Move `low` to `mid + 1`.
- If the total reaches the target, no larger cap can be the first to do so. Move `high` onto `mid`, which may be the first.

This is binary search on the answer: we halve the range of possible caps, not the list. The list doesn't need sorting. The picture below runs it until one cap is left.

<figure data-figure="halve-values"></figure>

A crossed-out cap can't be the first to reach the target. It can still be the closest, if it sits just below. So one check is left, and the picture below makes it.

<figure data-figure="last-look"></figure>

### When the target is out of reach

If the target is above the sum of the whole list, no cap reaches it. Then `low` keeps moving up and ends on the largest number. The cap below gives a smaller total, further away, so the largest number is returned.

### Traps

Don't return `low` without the last check. On `tie-goes-down`, two 4s with target 7, the search finds 4 with total 8. Cap 3 gives 6, which is just as close and smaller. Comparing with `<` instead of `<=` makes the same mistake there.

Don't start `high` at the target. On `no-answer-cap`, two 2s with target 100,000, that returns 99,999. The answer is 2, because every cap from 2 up gives the same total.

### Cost

Each total reads all `n` numbers, and each one halves the range of caps. That is O(n log max) time. With caps up to 100,000, about 17 rounds are enough. Only a few numbers are kept, so space is O(1).
