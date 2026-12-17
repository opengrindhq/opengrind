## Pattern

Greedy on sorted intervals. Sort by end, then decide each interval once, comparing it with the last one kept.

## Key insight

When intervals overlap, keep the one that finishes first. Whatever fits after a later end also fits after an earlier end, so this choice never costs a later interval.

## Questions that lead there

1. Show `question`. Which of these intervals can't stay together? What about the two that only touch?
2. Removing the fewest is the same as keeping the most. What do the kept intervals look like along the line?
3. Pick one interval to be the last in a chain. Which intervals could come just before it?
4. How do you get the longest chain that ends with it? Show `chain`, then step through it.
5. How many pairs does that look at for 100,000 intervals?
6. Show `room` at its first stage. Only one of these three can stay. Which would you keep, and why?
7. Now show the room each one leaves. Does it matter where a kept interval started?
8. Is there a later interval that fits after 5 or 7 but not after 4? Show the last stage.
9. So in which order would you take the intervals? What do you need to remember about the ones you kept? Show `walk`, then step through it.
10. The next interval starts before the last kept end. Why must it overlap, even when it starts before the kept one does?
11. What if you took the intervals in order of start instead? Show `by-start`, then step through it.

## Traps

- **Sorting by start.** Ask how much of the line a long interval closes when it starts first. Let them run `long-first-trap`.
- **Shortest first.** Ask whether a short interval can sit across two others that don't overlap each other. Let them run `middle-short-trap`.
- **Counting a touch as an overlap.** Ask what the statement says about intervals that meet at a point. Let them run `touching-chain`.
- **Moving the last end after dropping an interval.** Ask which interval is still in the way. Only a kept one closes the line.

## Prerequisites

- Sorting a list of pairs by one of the two numbers.
- Telling whether two intervals overlap.
- Saying why a greedy step is safe, at least informally.
