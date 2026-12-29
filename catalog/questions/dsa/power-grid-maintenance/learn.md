## Pattern

Union-find to group what is connected, then a pointer per group that only moves forward.

## Key insight

A station never comes back online. So in a grid's list, kept in increasing order, a pointer that passes an offline station never has to look at it again.

## Questions that lead there

1. Show `question`. Which stations could ever answer for station 1?
2. How would you answer one lookup with no preparation at all?
3. How much work is that for 100,000 lookups in one big grid? Which part of it is the same every time?
4. Do the grids change when a station goes offline? So when can we work them out?
5. How can we tell that two stations are in one grid? Show `join`, then step through it.
6. At the last link, both ends lead to the same root. What does that tell you?
7. We want each grid's stations in increasing order. Do we need to sort? Show `lists`, then step through it.
8. Could we store each grid's smallest station and always reply with it? Show `stale`, then step through it.
9. After station 1 goes offline, can it ever be the reply again? What does that let us do?
10. Show `walk`, then step through it. Before each lookup, ask where the marker will stop.
11. When station 4 goes offline, why doesn't the marker move?
12. One lookup may move the marker a long way. How far can all the lookups move it in total?

## Traps

- **Storing the smallest station once.** Ask: "What if that station is the one that goes offline?" Let them run `stale-minimum-trap`.
- **Running off the end of the list.** Ask what the reply is when the whole grid is offline. Let them run `grid-fully-offline`.
- **Skipping the check that x is online.** An online station answers for itself, even when a smaller one is online too. Let them run `only-online-queries`.
- **Cutting an offline station out of its grid.** Its links still hold the grid together. Let them run `star-hub-offline`.
- **Joining the two ends of a link instead of their roots.** Each new link then overwrites the parent an earlier one set. Let them run `star-hub-offline`.
- **Starting from the front at every lookup.** The replies are right, but the same offline stations are passed again and again. `chain-offline-in-order` makes that over a billion checks: Python runs out of time, and a faster language only hides the waste.

## Prerequisites

- Arrays of lists.
- What it means for two nodes of a graph to be connected.
- Counting the total work of a loop across all queries, not for one query.
