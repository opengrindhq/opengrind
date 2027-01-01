## Pattern

Connected components on a reduced graph: take out the removed nodes and their edges first, then walk what is left, one group at a time.

## Key insight

Once the invaded kingdoms and their roads are gone, a group is exactly what one walk can reach. So each survivor no walk has reached yet starts a new group.

## Questions that lead there

1. Show `question`. Which roads can still be used once the invaded kingdom is gone? Which kingdoms can 0 still reach?
2. With only the list of roads, how would you grow the group of one kingdom? Show `sweep`, then step through it.
3. Why isn't one sweep always enough? When do you know a group is complete?
4. Look at the grid in `sweep`. How many times is each road read? What happens with thousands of groups?
5. What could each kingdom store, so you never read a far-away road? Which roads should be left out? Show `cut`, then step through it.
6. From one survivor, how do you reach its whole group with those lists? Show `walk`, then step through it.
7. In `walk`, kingdom 4 has a road to 1, and 1 is waiting on the stack. Why isn't it put on again?
8. The first group is reached in the order 0, 4, 1. What must happen before it is stored?
9. Which kingdoms may start a walk? Why do the groups come out in the right order? Show `starts`, then step through it.
10. What do the cut, the walks and the sorting each cost?

## Traps

- **Grouping first and removing after.** Ask: "How do 0 and 2 reach each other without kingdom 1?" Let them run `bridge-invader`.
- **Starting a walk from an invaded kingdom.** It has no roads left, but it would still come out as a group of one. Let them run `star-hub`.
- **Marking a kingdom only when it is taken off the stack.** Two neighbours can both put it on, so it is listed twice. Let them run `example-4`.
- **Returning a group in the order it was reached.** With a stack walk, `cycle-broken` shows it: let them run it.

## Prerequisites

- Storing a graph as a list of neighbours for each node.
- A stack, or recursion, for walking a graph.
- A set or a list of flags for quick lookups.
