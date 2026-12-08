## Pattern

Visit everything reachable from a start, then move on to a start you have not visited. Count the starts.

## Key insight

A province is closed: no link leaves it. So a walk from one of its cities reaches all of it and nothing else. Each province is therefore found by exactly one start, and counting starts counts provinces.

## Questions that lead there

1. From one city, which other cities can you reach by following links?
2. Once you have walked one province, what can you say about the cities you did not reach?
3. How do you keep from starting a walk in a province you already walked?
4. Do two cities with different rows have to be in different provinces?
5. If three cities all link to each other, how many links do they have, and how many provinces?

## Traps

- **Distinct rows.** Ask whether cities at the ends of a chain have the same links as the middle. Let them run `chain-of-three`.
- **Marking only direct links.** Ask whether a city reached through another city belongs to the province. Let them run `loop-of-five`.
- **Counting links.** Ask what a link adds when the two cities are already linked through a third. Let them run `full-triangle`.

## Prerequisites

- Walking a graph with a stack or a queue.
- Keeping a record of visited nodes.
