## Pattern

Binary search on a list that isn't sorted: compare the middle with the value after it, and keep the half that must hold a peak.

## Key insight

If the list climbs from the middle to the next value, a peak lies after the middle. The climb turns down somewhere, or it reaches the end, where past the end counts as smaller. If the list falls there, a peak lies at the middle or before it.

## Questions that lead there

1. Show `question`. Which values are peaks? Why is the first value one of them?
2. How would you find a peak with no cleverness at all? Show `scan`, then step through it.
3. When the scan stops, why don't we have to check the value before it?
4. Which list makes the scan look at every pair? What does the question ask for instead?
5. Show `one-look` up to the two orange values. The list climbs there. What can happen as you keep walking right?
6. What if it never turns down? Now show the side with a peak.
7. If the list falls after the middle instead, where must a peak be? Could it be the middle itself?
8. Show `halve`, then step through it. The first look crosses out a peak. Why is that fine?
9. What do you know about the cells just outside `lo` and `hi` after every look?

## Traps

- **Dropping the middle on a fall.** Ask whether the middle could be the peak. Let them run `sharp-middle`, then show skip-trap and step through it.
- **Stopping at the first climb.** Beating the value before is only half of being a peak. Let them run `rising-run`.
- **Forgetting the ends.** Ask whether the first or the last value can be a peak. Let them run `falling-run` and `rising-run`.
- **Looking for the biggest value.** Any peak will do. Ask whether 7 in the fourth example would be accepted.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- Reading two neighbouring values as a climb or a fall.
