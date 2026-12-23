## Pattern

Reverse part of a linked list in place, with a dummy node in front so the head can change like any other node.

## Key insight

Lift each node after the range's first one to the front of the range. Each lands in front of the earlier ones, so the range ends up reversed, and its first node ends up last without ever being lifted.

## Questions that lead there

1. Show `question`. Which nodes change places, and which must stay?
2. What would you do if this were an array? Show `copy`, then step through it. What did it build that we don't need?
3. In the list itself, take the second node of the range and put it at the front. What does the range look like now?
4. Do the same with the third node. What do you notice about the order?
5. Which node of the range is never lifted, and where does it end up? Show `lifts`, then step through it.
6. How many lifts does a range of three nodes need? What about a range of one?
7. If the range starts at the head, which node is just ahead of it?
8. Which links must change to lift one node, and in what order? Show `links`, then step through one lift.
9. In the second lift, why does the lifted node link to `before.next`, and not to `current`?

## Traps

- **Returning the old head.** Ask: "If the range starts at position 1, which node is first now?" Let them run `head-moves`, then put up the old-head picture and step through it.
- **One lift too few.** Ask: "How many lifts does a range of three need?" Let them run `whole-list`.
- **Linking the lifted node to current.** It works for the first lift only. Ask what is at the front of the range by the second lift. Let them run `example-4`.
- **A range of one node.** Ask what the loop does when left equals right. Let them run `example-2`.

## Prerequisites

- Following and changing the `next` links of a linked list.
- Saving a node in a variable before changing the only link to it.
