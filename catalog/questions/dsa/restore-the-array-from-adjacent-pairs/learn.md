## Pattern

Find the ends of a chain, then follow it one link at a time.

## Key insight

Each value except the two ends sits next to exactly two others. So once you know who the neighbours are, the row is one walk from an end, and each step has only one new choice: the neighbour you did not just come from.

## Questions that lead there

1. How many pairs does each value appear in? Which values are different?
2. If you start at an end, how many choices do you have at the next value?
3. At a value in the middle, how do you tell which neighbour is the one you came from?
4. How do you find out who the neighbours of a value are, without scanning every pair each time?
5. The statement allows two answers. Which one does it ask for, and how do you pick it?
6. What happens when the row has only two values? Which value is the end?

## Traps

- **Turning back.** Ask: "At this value, which neighbour did you just come from?" Let them run `mixed-order`.
- **Starting from the wrong end.** Ask: "Both ends are valid starts. Which one does the statement pick?" Let them run `listed-reversed`.
- **Starting in the middle.** Ask: "If the walk starts at a value with two neighbours, how much of the row does it cover?" Let them run `long-line-eight`.

## Prerequisites

- Lists and maps, and how to store neighbours of each key.
- Walking a path without going back on yourself.
