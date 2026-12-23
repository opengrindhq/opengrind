## Pattern

Monotonic stack: keep what is still open in rising order, and settle each item the moment something shorter ends it.

## Key insight

A rectangle can keep growing until a shorter bar arrives. That bar shows where it ends, so measure it then. The new bar's height fits under the bars just closed, so its rectangle starts where theirs did.

## Questions that lead there

1. Show `question`. For a run of neighbouring bars, what decides how tall the rectangle can be?
2. How would you find the best one with no cleverness at all? Show `every-run`, then step through it.
3. About how many runs do 100,000 bars have?
4. Can the best rectangle stop below the top of its shortest bar? So how many heights are worth trying?
5. Let one bar set the height. Which way can its rectangle stretch, and what stops it? Show `right-only`, then step through it.
6. Walk left to right. While the bars keep rising, is any rectangle finished?
7. A shorter bar arrives. Which open rectangles does it end, and how wide is each?
8. Where does the new bar's own rectangle start? Show `open-rectangles`, then step through it.
9. The row is over and some rectangles are still open. What could close them?
10. How can so few measurements be enough? Show `settled`, then step through it.

## Traps

- **Stretching only to the right.** Ask: "Can the rectangle reach left from the bar that sets its height?" Let them run `min-on-tail`.
- **Forgetting the last bars.** Ask: "What closes a rising run at the very end?" Let them run `rising-run`.
- **Starting the new rectangle at its own bar.** Ask: "The bars you just closed were taller. Does this height fit under them?" Let them run `typical`.
- **Bars of height 0.** Ask: "What does a zero in the middle do to every open rectangle?" Let them run `zeros-separated`.

## Prerequisites

- Stacks, with push and pop.
- Widths counted from two positions.
- Adding up a loop's work over the whole run, not one pass at a time.
