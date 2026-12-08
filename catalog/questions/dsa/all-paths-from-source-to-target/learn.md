## Pattern

A depth-first walk from the first node that keeps the route so far, and saves a copy of the route each time it reaches the last node.

## Key insight

Every route is a walk from node 0, so one walk that remembers the route so far finds them all. When the walk comes back from an arrow, it takes that arrow's node off the route, so the next arrow starts from the right place.

## Questions that lead there

1. If a graph has 15 nodes, how many routes can it have at most? Could you find them one at a time, and check each one?
2. Suppose you stand at a node with three arrows. What must be true of the route before you try each arrow?
3. When the walk reaches the last node, what happens to the list you are building? What would you see in your answer if you saved the list without a copy?
4. After the walk saves one route, which route does it try next? What does it have to undo to get there?
5. Does a route ever need to visit a node twice? What does that tell you about marking nodes?

## Traps

- **Saving the list itself.** Every saved route changes as the walk goes on. Let them run `two-nodes`.
- **Marking nodes as seen.** A node reached by two routes is only walked once, so the second route is lost. Let them run `shared-sink`.
- **Stopping at the first route.** Ask what the question asks for. Let them run `bypass-route`.
- **Dead ends.** A node with no arrows is not the end. Let them run `no-route`.

## Prerequisites

- Recursion, and undoing a change on the way back out of it.
- Graphs as lists of arrows from each node.
