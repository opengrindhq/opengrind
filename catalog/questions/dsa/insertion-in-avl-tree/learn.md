## Pattern

Insert into a binary search tree, then repair balance on the way back up from the new leaf.

## Key insight

An insert changes heights only along the path back to the root. The first node on that path that is two levels lopsided is the only place that needs repair, and one or two local lifts restore it.

## Questions that lead there

1. What does a plain binary search tree do with 1, 2, 3 and 4 inserted in that order? How tall is it?
2. Which nodes change height when one leaf is added? Where does that path start and end?
3. Walking back up from the new leaf, what is the first node whose two sides differ by two?
4. Does the new value sit on the outer side of that node's heavier child, or on the inner side?
5. For each of those two cases, which node should move up, and where does the middle value go?
6. After the move, which heights need updating?

## Traps

- **One lift for every lean.** An inner-side insert needs two lifts. Ask: what does a single lift do to the middle value? Let them run `zigzag-trap`.
- **Never rebalancing.** Ask: how tall is the tree after seven values in order? Let them run `rising-short`.
- **Equal values.** Ask which side an equal value goes to, and whether the search and the balance check agree on that. Let them run `all-equal`.

## Prerequisites

- Binary search tree insertion and search.
- Subtree heights, and how a change at one leaf moves up the path.
- Level-order output of a tree with gaps for missing children.
