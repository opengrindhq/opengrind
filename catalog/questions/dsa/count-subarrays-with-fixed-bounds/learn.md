## Pattern

One scan that counts, for each end, how many starts work, from the last places a few values were seen. It is a counting form of the sliding window.

## Key insight

A run ending here counts when it starts after the last bad value and no later than the earlier of the two last bounds. A bad value is one outside the bounds. So the starts that work are one stretch, and three positions give its length.

## Questions that lead there

1. Show `question`. What must a run hold, and what must it avoid?
2. How would you count the runs with no cleverness at all? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. Look down one column of the grid. What do all those runs share?
5. Fix the end. If there is a value outside the bounds before it, which starts does that value spoil?
6. The run must also hold a `min_k` and a `max_k`. How late can it start and still hold both?
7. So which three positions do you need, and how many starts lie between them? Show `last-positions`, then step through it.
8. Stop when the 4 after the 7 joins. The last 2 is before the 7. How many starts work, and what does the subtraction give?
9. How large can the total get, and does it fit in 32 bits?

## Traps

- **Checking the range but not the bounds.** Ask: "Must a 2 be in the run, or only values from 2 to 4?" Let them run `missing-bound`.
- **Adding a negative count.** Ask what the subtraction gives when the earlier bound is before the last bad value. Let them run `bad-middle`.
- **Bounds in the wrong order.** Ask whether a run's smallest value can be above its largest. Let them run `inverted-bounds`.
- **A 32-bit total.** Ask how many runs a list of 100,000 equal values has. Let them run `all-max`.

## Prerequisites

- Keeping the last position of something while scanning a list.
- Counting how many integers lie in a range.
