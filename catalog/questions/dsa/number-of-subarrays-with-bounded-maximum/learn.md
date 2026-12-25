## Pattern

One pass that counts, for each end position, how many start positions work.

## Key insight

Fix where a piece ends. It must start after the last entry above the upper bound, and no later than the last entry in range. So the starts that work are one unbroken stretch, and one subtraction counts them.

## Questions that lead there

1. Show `question`. Which value of a piece decides whether it counts? May the other values be below the lower bound?
2. How would you count with no cleverness at all? Show `every-piece`, then step through it.
3. How many pieces is that for 100,000 entries?
4. Look down one column of the grid. What do all its pieces share?
5. For a piece that ends here, what does an entry above the upper bound do to the starts at or before it?
6. After that entry, which starts give a piece that is big enough?
7. So how many starts work for this end, using only two positions? Show `one-column`, then step through it.
8. When an entry below the lower bound joins, what happens to the count for that end?
9. What if the last entry in range comes before the last one that is too big?

## Traps

- **Forgetting the lower bound.** Ask: "Does a piece whose largest value is 1 count when the lower bound is 2?" Let them run `upper-bound-trap`.
- **Cutting the list at every entry outside the range.** Ask whether a small entry can sit inside a piece that counts. Let them run `run-trap`.
- **Adding a negative count.** Ask what the subtraction gives when an entry that is too big has just joined. Let them run `repeated-peak`.

## Prerequisites

- Subarrays, and keeping a largest value while scanning.
- Counting subarrays by where they end.
