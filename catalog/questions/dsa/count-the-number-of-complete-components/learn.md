## Pattern

Find the groups that a graph falls into, then test each group for a property that depends on its size and its edge count.

## Key insight

A group of `k` vertices is complete exactly when it has `k × (k - 1) / 2` links. Since no pair is linked twice, the count alone is enough. So you only need each group's vertex count and link count, not the links themselves.

## Questions that lead there

1. How many links must a group of four vertices have to be complete?
2. Can a group have enough links but still miss one pair? Why or why not?
3. If you merge the two ends of every link, what does each final group represent?
4. Which group does a link belong to, and how do you add it to that group's count?
5. Does a lone vertex need any pairs to be checked?

## Traps

- **Counting every group.** Ask whether a group with a missing link is complete. Let them run `path-trap`.
- **Checking one vertex only.** Ask whether one vertex touching all others means the others touch each other. Let them run `star-trap`.
- **Forgetting the lone vertex.** Ask what a single vertex needs to be complete. Let them run `lone-vertex`.

## Prerequisites

- Graphs as links between vertices, and what a group of connected vertices is.
- A simple way to merge groups as links are added.
