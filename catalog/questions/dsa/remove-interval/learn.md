## Pattern

A sorted list of ranges, with one range cut out of it.

## Key insight

Each interval loses at most a left part and a right part, and the rest stays. Checking each interval against the removed range on its own is enough, because the order never changes.

## Questions that lead there

1. Can an interval ever be split into more than two pieces by one removed range?
2. If an interval starts before the removed range, which part of it is outside the range?
3. What should happen to an interval that sits entirely inside the removed range?
4. If the removed range only touches an interval at one point, is anything cut?
5. Do the pieces you keep come out in the right order without sorting? Why?

## Traps

- **Dropping whole intervals.** Ask: "Does an interval that overlaps the removed range have anything left outside it?" Let them run `cut-many-from-ends`.
- **Keeping the whole interval.** Ask what happens to the part inside the removed range. Let them run `single-interval-inside`.
- **Touching ends.** Ask whether a point is a piece with length. Let them run `touching-end`.

## Prerequisites

- Comparing numbers and taking a minimum or a maximum of two values.
- Reading a list of intervals in one pass.
