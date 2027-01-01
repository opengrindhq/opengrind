## Pattern

Bitmask dynamic programming: take one group a point at a time, and keep the least total for each set of linked points in the other group.

## Key insight

Once some first-group points are done, only which second-group points are linked matters for the rest. Who linked them doesn't. So each set needs just its least total.

## Questions that lead there

1. Show `question`. Which points need a link? Is it enough to look after the first group?
2. What if every first-group point takes its cheapest link? Try it on `cost = [[2, 5], [3, 9]]`. Who is left out, and what does it cost to link that point?
3. How would you be sure to find the least total, with no cleverness at all? Show `every-pick`, then step through it.
4. How many picks is that for 12 points and 12 points?
5. Look at the two middle columns, 11 and 8. Which second-group points does each one link?
6. If a third first-group point came next, could the 11 ever beat the 8?
7. So what must we remember after each point, and what can we forget?
8. On its turn, what can a point do? What must it pay if it adds no new point to the set?
9. Show `every-set`, then step through it. Before each step in A1's turn, ask which box it starts from and what it adds.
10. How can one integer stand for a set of up to 12 points?

## Traps

- **Taking the cheapest link first.** Ask who is left out afterwards, and what that costs. Let them run `cheapest-first-trap`.
- **A free turn.** A point that adds nothing to the set still needs a link. Let them run `example-1`: it returns 3 instead of 7.
- **One new link per turn.** Ask whether one point may have to serve two. Let them run `one-point-two-links`: it returns 11 instead of 4.
- **Changing the totals in place.** If this point's totals overwrite the old ones too early, a later step can start from a turn that hasn't paid. Keep the old row until the turn ends.

## Prerequisites

- Dynamic programming with one row that is rebuilt on each pass.
- Bit operations: testing a bit, and turning one on.
