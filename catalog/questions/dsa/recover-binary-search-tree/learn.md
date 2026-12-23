## Pattern

Read a search tree in order, left side, node, right side, and look for the places where the values fall.

## Key insight

Read in order, a search tree only rises. The swap put a large value too early and a small value too late. The large one is the earlier node of the first break. The small one is the later node of the last break. If the two are neighbours in order, there is one break and it gives both.

## Questions that lead there

1. Show `question`. How could you check that a tree is a search tree by reading it once?
2. How would you find the pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 1,000 nodes, and what does each check cost?
4. Show `two-breaks` at its start. Which columns look out of place? Is each one too tall or too low for where it stands?
5. A break is a column taller than the next one. At the first break, which of the two is the wrong one? At the last break? Step through `two-breaks`.
6. What if the two values are next to each other in order? Step through `one-break`. How many breaks are there?
7. Each comparison uses only the node visited just before. So what is the list still for?
8. After a left side is done, how does the walk get back up without a stack? Which pointer in that side is free? Show `links`, then step through it.
9. When is each link removed, and what happens if one is left behind?

## Traps

- **Swapping the two neighbours at the first break.** The two wrong values can be far apart. Ask which value of the first break is really wrong. Let them run `far-leaves`.
- **Waiting for two breaks.** With neighbours in order there is only one, so nothing is swapped. Ask which two nodes it names after the first break. Let them run `adjacent-swap`.
- **Checking parents and children only.** A node can sit well between its parent and its children and still be wrong. Ask what the reading in order shows. Let them run `far-leaves`.
- **Stopping the linked walk early.** Links not yet removed leave a cycle in the tree. Ask what is still linked at the first break.
- **A deep chain.** A walk by recursion goes 1,000 calls deep, and a stack can hold as many nodes. Let them run `long-chain`.

## Prerequisites

- Reading a binary tree in order, with a stack or recursion.
- Why a search tree read in order gives sorted values.
- Changing a node's pointer and setting it back.
