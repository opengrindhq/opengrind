## Pattern

Intervals on a line. Check whether any two of them overlap by putting them in order first.

## Key insight

Two meetings clash when each starts before the other ends. Once the meetings are in start order, any clash shows up between two neighbours, so one pass over the sorted list is enough.

## Questions that lead there

1. When do two meetings clash? Write the condition for two specific meetings.
2. How many pairs are there for 10,000 meetings? Is checking them all practical?
3. Does the list come in time order? What does that mean for which neighbours you should compare?
4. If you could put the meetings in some order first, which order would make a clash easy to see?
5. Once they are in that order, which meeting could clash with a given one, and where in the list is it?
6. What should happen when one meeting ends at the exact moment the next one starts?

## Traps

- **Checking neighbours in the given order.** Ask: "The list is not sorted. Which meetings are next to each other in time?" Let them run `neighbour-trap`.
- **Calling a touch a clash.** Ask what it means for one meeting to end at the moment another begins. Let them run `touch-trap`.
- **Forgetting the empty list** (`no-meetings`). No meetings means nothing can clash, so the answer is true.
- **Same start time** (`same-start`). Two meetings that begin together always clash, since each one starts before the other ends.

## Prerequisites

- Sorting a list of pairs by one field.
- Comparing two ranges to see whether they overlap.
