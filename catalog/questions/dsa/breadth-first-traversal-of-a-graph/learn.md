## Pattern

Breadth-first search from one vertex: handle the vertices in the order they were reached, each one once.

## Key insight

Vertices are handled in the order they are reached. So one list is both the answer and the waiting line, read with an index. A vertex is marked at the moment it joins the line, so it can never join twice.

## Questions that lead there

1. Show `question`. Vertex 0 points at 2 and 1. Which is visited first, and why?
2. Vertex 2 leads to 3. Is 3 visited before or after 1?
3. Two lists name vertex 3. How would you know, the second time, that you already have it?
4. What does it cost to search the answer for that? Show `search`, then step through it.
5. What could answer the same yes-or-no question in one look?
6. Which vertices in the list are still waiting, and which one is next? Show `walk`, then step through it.
7. What happens with a repeated entry, or a vertex that names itself? Show `marks`, then step through it.
8. What if the vertex added last were taken first? Show `stack`, then step through it.
9. What if a vertex were marked only when it is handled? Show `late`, then step through it.
10. Why does no vertex two edges away come before one that is one edge away?

## Traps

- **Taking the vertex added last.** Ask which of two waiting vertices a stack hands back first. Let them run `two-children-order`.
- **Marking a vertex only when it is handled.** Ask how many times a vertex can join the line before that. Let them run `shared-neighbour`.
- **Searching the list to see if a vertex was reached.** Ask what each search costs when the list is long. Let them run `long-star`.

## Prerequisites

- Graphs as adjacency lists.
- A list that you add to at the end and read by index.
