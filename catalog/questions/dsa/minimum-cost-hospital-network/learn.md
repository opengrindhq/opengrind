## Pattern

Minimum spanning tree with one added box. When some choices sit inside a single place, link each of them to a shared hub.

## Key insight

A hospital is a line from its city to the hub. Then every choice is a line, and the cheapest line that joins two groups is always safe.

## Questions that lead there

1. Show `question`. What are the ways for city 3 to reach a hospital?
2. What if we plan all the roads first and open hospitals last? Show `roads-first`, then step through it.
3. What did the last road cost, and what did it save?
4. So roads and hospitals must be compared with each other. A road joins two cities. What could a hospital join? Show `hub` with the map only, then add the hub and its lines.
5. How can you tell from this picture that a city reaches a hospital? Now show the green plan.
6. Some lines are already chosen. When is one more line useless, even a cheap one?
7. Of the useful lines, which would you choose first?
8. Could that choice cost you more later? Show `swap` up to the full plan. Then add the cheapest join, and ask which line can go.
9. If a line is useless now, can it become useful later? So how many times must you read each line, and in what order?
10. How can you tell quickly that two boxes are in one group? Show `cheapest-first`, then step through it.
11. Why are the hospitals in cities 1 and 2 skipped, when the one in city 3 is chosen at the same price?

## Traps

- **All the roads first.** Ask: "What if a hospital costs less than the road that would save it?" Let them run `cheap-hospitals-trap`.
- **Every road cheaper than a hospital.** A cheap road is still a waste between two cities that are joined already. Let them run `ring-of-four`.
- **One hospital for the whole map.** Ask what happens to a city that no built road reaches. Let them run `free-roads`.
- **Too few boxes.** The hub is a box too. Ask how many boxes there are when there is one city. Let them run `single-city-free-hospital`.

## Prerequisites

- Sorting by a key.
- What it means for two cities to be linked through others.
- Union-find helps, but the lesson builds it from the parents.
