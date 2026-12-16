## Pattern

Sort by start, then one walk that keeps only the last group open.

## Key insight

Once the intervals are sorted by start, a gap finishes everything to its left. Every later interval starts after the gap, so none can reach back. Only the last group can still grow, and its end is the one number to compare with.

## Questions that lead there

1. Show `question`. Which of these bars belong together, and how can you tell?
2. With no cleverness at all, how would you join them? Show `pairwise`, then step through it.
3. After a join, why does the search go back to the first pair? What does that cost on a long list?
4. Show `gap` up to the bars. Reading from left to right, when do you know a group can't grow any more?
5. Show the gap. Can an interval that starts after it overlap anything before it?
6. So which groups does a new interval have to be compared with, and with which number? Show the groups.
7. What order makes sure we meet the bars from left to right?
8. Show `walk`, then step through it. Before each step, ask: does this bar join, or start a new group?
9. At the bar that sits inside the group, which end should the group keep?
10. What if we sorted by end instead? Show `by-end`, then step through it.

## Traps

- **Treating touching intervals as apart.** Ask whether 2 to 5 and 5 to 6 share a point. Let them run `touch-at-a-point`.
- **Copying the new end.** A short interval inside a long one must not cut the group back. Let them run `nested-inside`.
- **Sorting by end.** A long interval then arrives after groups it should have joined. Let them run `inner-starts-later`.
- **Joining neighbouring whole numbers.** Ask whether 1 to 2 and 3 to 4 share a point. Let them run `neighbouring-whole-numbers`.

## Prerequisites

- Sorting a list of pairs by their first value.
- One pass over a list that keeps a running value.
