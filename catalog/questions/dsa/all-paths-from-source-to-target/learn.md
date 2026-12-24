## Pattern

Depth-first search with backtracking: follow an arrow, go on from there, then take the node off the route and try the next arrow.

## Key insight

Every route is a walk from node 0, so taking every arrow out of every node reached finds them all. One list can hold the route, as long as each node comes off again when the walk comes back from it.

## Questions that lead there

1. Show `question`. Which node does every route start with, and where may it go next?
2. Why not write out every ordered list of nodes and check each one? How many would 15 nodes give?
3. You stand at a node with two arrows. What do you do with the second one while you follow the first?
4. Show `every-walk`, then step through it. What happens at node 2, and why is nothing saved there?
5. The walk reaches node 3 a second time. Should it go on from there again?
6. How does the walk know which nodes led to where it is now?
7. Show `one-list`, then step through it. What has to happen to the list before node 1 can try its second arrow?
8. The list reads like a whole route. What goes wrong if you save the list itself and not a copy?
9. What if every node could be visited only once in the whole walk? Show `marked-seen`.
10. How do you know that no route is missed, and that the walk always ends?

## Traps

- **Saving the list itself.** Every saved route changes as the walk goes on. Let them run `two-nodes`.
- **Not taking the node off.** Ask: "The walk is back at node 0. What should the list hold?" Let them run `shared-sink`.
- **Marking nodes as seen for the whole walk.** The second route into a shared node is lost. Let them run `shared-sink`.
- **Stopping at the first route.** Ask what the question asks for. Let them run `bypass-route`.
- **Saving at any node with no arrows.** Ask: "Is a dead end the last node?" Let them run `no-route`.

## Prerequisites

- Recursion, and what a call still knows when the call it made returns.
- A graph kept as a list of arrows for each node.
