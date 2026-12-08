## Pattern

Find the best route through a graph when the value of a route is built by multiplying its parts, and every part is at most one.

## Key insight

Each link can only lower a route's chance, because every probability is at most 1. So once a node has been reached with some chance, the first time it is taken off the frontier in order of highest chance, that chance is final. Settle nodes in that order, and each one is settled exactly once.

## Questions that lead there

1. If you extend a route by one more link, what happens to its chance?
2. What does that say about the routes worth extending?
3. For each node, which chance do you need to remember?
4. If you always move on from the most promising unfinished node, why can you stop the first time the end node is reached?
5. Which data structure gives you the most promising unfinished node quickly?

## Traps

- **Following the most likely link at each step.** Ask: "Is the single best first link always part of the best route?" Let them run `greedy-trap`.
- **Scanning the link list once.** Ask what happens when a link is listed before the link that feeds it. Let them run `one-pass-trap`.
- **Forgetting that links go both ways.** Ask whether a link `[3, 0]` can be used from node 0. Let them run `reverse-direction`.
- **No route at all.** Ask what the answer should be when the end node cannot be reached. Let them run `no-path`.

## Prerequisites

- Graphs as adjacency lists.
- Breadth-first search, and why a shortest route is not always the best one here.
- Priority queues, and what it means to pop the best item first.
