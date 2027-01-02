## Pattern

Sort by start, then one walk that carries the largest end of everything before.

## Key insight

Once the intervals are sorted by start, each side needs one check. On the right, the next interval has the smallest start, so it speaks for all the later ones. On the left, the largest end speaks for all the earlier ones, and it may belong to an interval many places back.

## Questions that lead there

1. Show `question`. Which bars stand alone, and what makes two bars overlap?
2. With no cleverness at all, how would you test one interval? Show `every-pair`, then step through it.
3. Which rows of the grid are the long ones? What does that cost when most of 100,000 intervals are isolated?
4. Put the bars in order of start. Which later bar could reach this one first? If that one doesn't, can any bar after it?
5. Is looking at just one bar before it enough too? Show `neighbours`, then step through it up to the first red bar.
6. Which bar did the shortcut miss, and why was it not the one just before?
7. What one number about all the earlier bars would have caught it?
8. Show `walk`, then step through it. Before each step, ask: which side of the red line does this bar start on?
9. If a bar starts before the red line, how do we know the bar that ends there really covers its start?
10. Which bars move the red line: only the isolated ones, or all of them?

## Traps

- **Checking only the two neighbours.** A long interval further back can still reach this one. Let them run `nested-trap`.
- **Saving the latest end.** A short interval inside a long one must not pull the number back. `nested-trap` catches this too.
- **Letting touching intervals pass.** Ask whether 1 to 2 and 2 to 3 share a point. Let them run `touch-chain`.
- **Skipping equal intervals in the pair check.** Skip the interval's own position, not every interval with the same values. Let them run `same-twice`.
- **Updating the largest end only for kept intervals.** Let them run `stacked-overlap`.

## Prerequisites

- Sorting a list of pairs by their first value.
- One pass over a list that keeps a running maximum.
