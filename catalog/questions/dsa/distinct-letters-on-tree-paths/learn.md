## Pattern

Heavy-light decomposition: cut a tree into chains so any path is a few stretches of one line. A segment tree over that line answers each stretch.

## Key insight

Always step down to the child with the biggest part of the tree, and a path crosses only about log n chains. OR of letter bits joins the pieces without counting a letter twice.

## Questions that lead there

1. Show `question`. Which nodes are on the path from 4 to 6, and which letters do they hold?
2. How would you answer one query with no cleverness? Show `every-node`, then step through it.
3. With 100,000 nodes and 100,000 queries, what makes that slow?
4. If the tree were one long line, a path would be one stretch of it. How could a tree be cut into lines?
5. At a node with two children, which child should the line go on to, so that we rarely have to change lines? Show `chains`, then step through it.
6. Two ends are on different chains. Which one do you move first, and where does it go next? Show `pieces`, then step through it.
7. Going up from the top of a chain, why does the part of the tree at least double? What does that say about the number of pieces?
8. Two pieces both hold an a. What can you store for a piece so that joining them counts it once?
9. How do you get the letters of a long stretch without reading every place? Show `read-blocks`, then step through it.
10. Node 6 changes its letter. Which blocks can be wrong now? Show `one-change`, then step through it.

## Traps

- **Adding the counts of the pieces.** Ask what happens to a letter found in two pieces. Let them run `sum-per-segment-trap`.
- **Moving the deeper node.** What matters is whose chain starts deeper, or the climb can jump past the meeting point. Let them run `sum-per-segment-trap`.
- **Only turning bits on after a change.** Ask where the old letter went. Let them run `old-letter-gone`.
- **Raising the weight on a change.** Only queries are numbered. Let them run `example-2`.
- **Stopping when both ends are on one chain.** The last stretch still has to be read. Let them run `example-3`.

## Prerequisites

- Walking a tree without recursion, and the size of each node's part of the tree.
- A segment tree with a change at one place and a question about a range.
- Bits of a number, and OR.
