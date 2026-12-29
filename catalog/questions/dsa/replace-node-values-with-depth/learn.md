## Pattern

Breadth-first search on a tree stored as a list. Each node hands its own depth plus one to its children.

## Key insight

A child is one line lower than its parent, and the list names every parent before its children. So one pass in list order finds every depth.

## Questions that lead there

1. Show `question`. Which slots belong to the root? Which belong to the next node in the list?
2. A missing child is marked -1. Does it own any slots of its own?
3. With no cleverness at all, how would you find the depth of one node? Show `climbs`, then step through it.
4. Look at the orange part of a climb. When did we make that climb before?
5. So what is the only thing you need to know to label a child?
6. In what order must the nodes be labelled, so that a parent is always done first?
7. Where do you keep the nodes that have been read but not labelled yet? Which one do you take next?
8. Show `hand-down`, then step through it. Why does the bracket always sit on the children of the green node?
9. How many times is each slot read? What does that make the cost?
10. Can the slot number alone give the depth? Show `slot-number`, then step through it.

## Traps

- **Reading the depth from the slot number.** It works until a child is missing. Let them run `chain-four`, then ask how many lines the last node hangs below the root.
- **Taking the newest waiting node.** The next two slots then go to the wrong parent. Let them run `two-branches-seven`, and ask which node owns slots 3 and 4.
- **Queuing a missing child as if it were a node.** Its -1 is overwritten with a depth, and it uses up slots that belong to others. Let them run `example-3`.
- **Adding one to the depth for every node taken.** Two children of one parent must get the same depth. Let them run `full-seven`.

## Prerequisites

- What a binary tree is: root, child, parent, depth.
- A queue: take from the front, add at the back.
