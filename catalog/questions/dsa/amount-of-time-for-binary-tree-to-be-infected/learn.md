## Pattern

Breadth-first search from one node of a tree, after writing down every link in both directions.

## Key insight

The infection moves one link a minute, up as well as down. So a node falls ill at the minute equal to its distance from the start, and the answer is the largest distance.

## Questions that lead there

1. Show `question`. Which node falls ill at minute 1? Is it above or below the start?
2. How is the minute a node falls ill related to its distance from the start?
3. What if we only measure how deep the tree goes below the start? Show `only-down`, then step through it.
4. What is the first move on the route to the red nodes?
5. A node knows its children. What else must it know before we can follow the infection? Show `links`, then step through it.
6. How many neighbours can one node have now?
7. The start is infected. Whose links do we follow next, and in what order? Show `spread`, and step as far as node 10.
8. Node 10 links back to 5. What goes wrong if we infect 5 again?
9. Step to the end. When do we know we are finished, and which number is the answer?
10. How many times is each link looked at in total?

## Traps

- **Going down only.** Ask which way the infection moves from the start besides down. Let them run `down-only-trap`.
- **Measuring from the root.** Ask whether the answer changes when the start changes. Let them run `far-leaf-trap`.
- **Following a link straight back.** Ask what is in the list of a child that was just infected by its parent.
- **Recursing down a long chain.** Ask how deep the calls go when each node has one child. Let them run `left-chain`.
- **Counting the start as minute 1.** Ask for the answer when the tree has one node. Let them run `lone-node`.

## Prerequisites

- Binary trees, and visiting every node with a stack.
- Hash maps that hold a list for each key.
- A queue: first in, first out.
