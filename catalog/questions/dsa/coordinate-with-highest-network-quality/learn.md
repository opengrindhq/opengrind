## Pattern

Brute force over a small box: first prove where the answer must be, then try every candidate there.

## Key insight

A point past the last tower can move straight back to the towers' edge, and every tower gets closer. So the answer is always between 0 and 50 on each side, which is only 2,601 points.

## Questions that lead there

1. Show `question`. How much signal does a tower give on its own point? One step away? On the diagonal, with this radius?
2. Work out the quality at (0, 0) together. Which towers reach it?
3. Is the best point always a tower's own point? Show `only-towers`, then step through it.
4. The plane has no end. How far out can a point still get any signal?
5. Show `every-total`, then step through it. Ask for a point's total before showing it.
6. Show `pull-back` at its first stage. If this point moves up to the last tower row, what happens to each distance?
7. Show the next stage. So what happens to each signal, and who wins if the totals tie?
8. Show the last stage. With towers between 0 and 50, which points are left to try, and how many is that?
9. Do we need to store all those totals? What is enough to remember?
10. In which order should the scan go, and what should it do on an equal total? Show `moves-on-tie`, then step through it.

## Traps

- **Trying only the towers' own points.** Ask what a point one step from three towers collects. Let them run `triangle-spot`.
- **Moving to a later point on a tie.** Ask which of two equal points the scan meets first. Let them run `two-on-line`.
- **Scanning y in the outer loop.** The smallest x must win before the smallest y. Let them run `smaller-x-first`.
- **Rounding only the sum.** Each signal is rounded down by itself. Let them run `round-each-signal`.
- **Testing reach with `<`.** A tower exactly one radius away still counts. Let them run `example-3`.
- **Stopping at 49.** The box includes 50. Let them run `far-corner`.
- **Counting steps along the axes.** The distance is a straight line. Let them run `diagonal-pair`.

## Prerequisites

- Nested loops over a grid of points.
- The straight-line distance between two points.
- Keeping the best value seen so far.
