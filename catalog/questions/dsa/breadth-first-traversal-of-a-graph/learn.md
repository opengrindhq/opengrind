## Pattern

A level-by-level walk over a graph. Vertices reached first are handled first, and a vertex is handled once no matter how many edges lead to it.

## Key insight

Vertices are handled in the order they are reached. So the list of reached vertices is both the order of the walk and the waiting line. A vertex is marked as soon as it is reached, which keeps it from joining the line twice.

## Questions that lead there

1. Which vertex is handled right after 0, and why that one?
2. When a vertex is handled, where do the vertices it reaches go relative to those already waiting?
3. What must be true of a vertex the second time an edge leads to it?
4. When should a vertex be marked as seen: when it is reached, or when it is handled?
5. Which part of your structure is removed from, and what does removing cost?

## Traps

- **Taking the last vertex instead of the first.** Ask which vertex a stack hands back first. Let them run `two-children-order`.
- **Marking a vertex only when it is handled.** Ask how many times a vertex can join the line before it is handled. Let them run `shared-neighbour`.
- **Searching the list to see if a vertex was seen.** Ask what each check costs when the list is long. Let them run `long-star`.

## Prerequisites

- Graphs as adjacency lists.
- Keeping a set of seen vertices.
