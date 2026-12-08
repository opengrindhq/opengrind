## Pattern

Pick the cheapest set of links that keeps everything connected, by taking links in cost order and skipping any that close a loop.

## Key insight

Cheapest first works as long as each link joins two groups that are not yet joined. Checking that quickly is what a union-find structure is for.

## Questions that lead there

1. Do you need every road, or only enough to connect everything?
2. If each city starts as its own group, what does a road do to the groups?
3. When is a road useless?
4. Which order of roads lets you take the cheapest ones first?
5. How do you tell quickly that two cities are already in one group?

## Traps

- **Taking the cheapest roads blindly.** Ask: "Do three cheap roads always reach all four cities?" Let them run `trap-cheap-cycle`.
- **Roads listed one way.** Ask whether a road listed from 2 to 1 can be walked from 1. Let them run `trap-reverse-listed`.
- **Cities that cannot connect.** Ask what the answer is when one city has no road. Let them run `edge-impossible-pair`.

## Prerequisites

- Sorting by a key.
- Union-find, or any way to tell two cities apart by group.
