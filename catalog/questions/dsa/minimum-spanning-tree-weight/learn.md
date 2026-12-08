## Pattern

Build the cheapest connected set by taking edges in order of weight, skipping any that would close a loop.

## Key insight

The cheapest edge that does not close a loop is always safe to keep. If a best solution left it out, some dearer edge across the same split could be swapped for it, and the total would not go up.

## Questions that lead there

1. If you could keep only enough edges to connect everything, which would you want first?
2. When would a cheap edge be a bad choice to keep?
3. How can you tell that adding an edge would close a loop?
4. Why is the cheapest safe edge always part of some best answer?
5. What order do the edges need to be looked at in, and what does sorting cost?

## Traps

- **Cheap edges that loop.** Ask: "Can three cheap edges that go round a triangle all be kept?" Let them run `cheap-triangle`.
- **Any tree will do.** Ask: "Does the walk look at the weights when it picks an edge?" Let them run `heavy-first-edge`.

## Prerequisites

- Sorting a list by a key.
- Graphs as lists of edges.
- A union-find structure, or a way to check whether two nodes are already connected.
