## Pattern

Intervals on a line. Put them in order of start, then compare each one with its neighbour only.

## Key insight

Two meetings clash when both are running at once: the later start comes before the earlier end. In start order, a meeting can only clash with an earlier one if it clashes with the one just before it. As long as no clash has been found, every meeting before that neighbour ended by the time the neighbour began. So one pass over the sorted list, one check a meeting, finds any clash.

## Questions that lead there

1. Show `question`. Pick two meetings. When are both running at once? Say it with their starts and ends.
2. What about two meetings where one ends at the exact moment the other begins? The statement allows it. Which comparison keeps it allowed?
3. With no cleverness at all, how would you find a clash? Show `every-pair`, then step through it. Before each step, ask: is there a gap between these two, or a stretch where both run?
4. How many pairs did that take for five meetings? How many for 10,000?
5. The list comes in no particular order. If you put it in order of start, which meetings could the next one clash with?
6. Say the walk has found no clash so far. Which earlier meetings can still be running when the next one starts? Why only the one just before it?
7. Show `sort-then-scan`, then step through it. At each step, ask why the grey pairs need no check. At the end, ask why the crossed pairs never need one.
8. What does the sort cost, and what does the walk cost? Which one sets the total?

## Traps

- **Checking neighbours in the given order.** Ask: "The list is not sorted. Which meetings are next to each other in time?" Let them run `neighbour-trap`.
- **Calling a touch a clash.** Ask what it means for one meeting to end at the moment another begins. Let them run `touch-trap`.
- **Checking against the first meeting only.** Ask which earlier meeting is the last to start. Let them run `late-clash`.
- **Forgetting the empty list.** No meetings means nothing can clash, so the answer is true. Let them run `no-meetings`.
- **Same start time.** Two meetings that begin together always clash, since each one starts before the other ends. Let them run `same-start`.

## Prerequisites

- Sorting a list of pairs by their first value.
- Telling whether two stretches of time overlap.
