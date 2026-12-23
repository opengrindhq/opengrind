## Pattern

Minimum spanning tree: take roads from cheapest to dearest, and skip any road inside one group.

## Key insight

The cheapest road that joins two groups is always safe to build. Any full plan without it can swap a road for it and cost no more.

## Questions that lead there

1. Show `question`. Do you need every road here, or only some of them?
2. Some roads are already built. When is one more road useless, even a cheap one?
3. If each city starts as its own group, what does a useful road do to the groups?
4. Which useful road would you build first, and which after that? Show `scan`, then step through it.
5. How many roads does that read for 1,000 cities and 200,000 roads? Which reads are wasted?
6. Could building the cheapest join now cost you more later? Show `swap` up to the full plan, and ask what happens when the cheapest join is added.
7. Which road can go once there is a loop? Now show the road to drop.
8. If a road is useless now, can it become useful later? So what order lets you read each road once?
9. How can you tell quickly that two cities are in one group? Show `cheapest-first`, then step through it.
10. How many roads have you built when all `n` cities are linked? What if the walk ends with fewer?

## Traps

- **Adding up the cheapest roads.** Ask: "Do three cheap roads always reach all four cities?" Let them run `trap-cheap-cycle`.
- **Treating a road as one-way.** Ask whether a road listed from 2 to 1 can be used from city 1. Let them run `trap-reverse-listed`.
- **Returning a total for cities that can't connect.** Ask what is left when one city has no road. Let them run `edge-impossible-pair`.
- **Joining the cities and not their roots.** Ask: "If you change the parent of a city that isn't a root, who gets left behind?" Use three cities and the roads 1-2, 1-3 and 2-3, cheapest first. If the second road moves city 1 under 3, city 2 is left behind, and the road 2-3 is built for nothing.

## Prerequisites

- Sorting by a key.
- What it means for two cities to be linked through others.
- Union-find helps, but the lesson builds it from the group labels.
