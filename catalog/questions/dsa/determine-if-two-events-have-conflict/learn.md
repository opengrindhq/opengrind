## Pattern

Compare two ranges by their ends.

## Key insight

Two closed ranges miss each other only when one of them finishes before the other begins. Any other arrangement, including a single shared endpoint, is a clash.

## Questions that lead there

1. How would you put two times like `10:30` in order?
2. Draw both events on a line. When are they apart?
3. Can one event start after the other one has ended? What about the reverse?
4. If the events touch at one moment, which of your comparisons still holds?
5. Which two checks cover every way the events can miss each other?

## Traps

- **Strict comparison.** Ask: "What if one event ends at the exact moment the other begins?" Let them run `touch-at-one-moment`.
- **One side only.** Ask: "Does the second event have to start before the first one ends too?" Let them run `second-starts-late`.
- **Ignoring the minutes.** Ask: "What do the minutes tell you that the hour cannot?" Let them run `hours-only-trap`.

## Prerequisites

- Comparing numbers and reading a time of day.
- Closed ranges: whether the endpoints count.
