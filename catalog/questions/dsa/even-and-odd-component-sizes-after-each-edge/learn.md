## Pattern

Union-find with a size at each root, and running counters corrected at each merge.

## Key insight

A road can change only the two groups it joins. Take out the old groups that counted, put in the merged one, and both counters are right again.

## Questions that lead there

1. Show `question`. After all six roads, which groups are there, and is each one good or bad?
2. After the first road, five cities are still alone. Do they count?
3. How would you answer after each road with no cleverness at all? Show `recount`, then step through it.
4. Stop at road 0–2. What changed, and how much did we read to find that out?
5. What does that cost for 100,000 cities?
6. When one road is added, how many groups can change?
7. Say you keep the number of even groups and the number of odd groups. When two groups join, what comes out, and what goes in?
8. What comes out for a city that was alone?
9. How can you find a city's group, and its size, without reading every label? Show `counters`, then step through it.
10. Stop at road 2–3. Which size left each counter, and which size went in?

## Traps

- **Counting a city alone as an odd group.** Ask: "After the first road, how many groups have at least two cities?" Let them run `three-cities`.
- **Adding the new group but leaving the old ones in.** Ask: "Two pairs just became one group. How many even groups are there?" Let them run `two-pairs-then-join`.
- **Merging when both cities already share a root.** The group is added to itself. Let them run `example-2`.
- **Reading the size at the city, not at its root.** Only the root's size is kept up to date. Let them run `example-1`.
- **Returning even minus odd.** With more odd groups it goes below zero. Let them run `three-cities`.

## Prerequisites

- What a graph is, and what it means for two nodes to be connected.
- Following parents up a tree to its root.
- Telling an even number from an odd one with the remainder.
