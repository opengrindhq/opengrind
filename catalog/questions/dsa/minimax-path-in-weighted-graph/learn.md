## Pattern

Union-find over sorted edges: merge groups from the lightest edge up, and stop when the two ends share a group.

## Key insight

A path with score at most L exists exactly when edges of weight L or less join the source to the target. So the weight that first joins them is the answer.

## Questions that lead there

1. Show `question`. What does the direct edge from 0 to 4 score? Can you find a path that scores less?
2. Does it matter how many edges a path has, or what its weights add up to?
3. Suppose only edges of weight 5 or less are allowed. Can 0 still reach 4? What does that say about every path?
4. How would you find the smallest limit that works, with no cleverness at all? Show `limits`, then step through it.
5. Why is it enough to try the weights that appear in the list?
6. Look at the rows of the grid. What does each search do that the one before it already did?
7. When the limit goes up, can two joined vertices ever come apart? So what could you keep?
8. How can you tell quickly that two vertices are in one group? Show `merge` at its start, and explain what a root is.
9. Step through `merge`. Before the edge of weight 5, ask which arrow will change.
10. At weight 7, why can't any path score less?

## Traps

- **Reading the edges as listed.** Ask: "Which edge does your code merge first, and must a good path use it?" Let them run `input-order-trap`, then show the picture of it, list-order.
- **Finding the path with the smallest total.** Ask: "Is the score a sum or a maximum?" Let them run `example-1`. The smallest total goes by the edge of weight 9, but the answer is 7.
- **Pointing a vertex at a vertex, not a root at a root.** Ask what happens to the rest of its old group. Let them run `star-hub`, where the ends never seem to meet.
- **Merging on until every vertex is joined.** Ask: "Which two vertices does the question care about?" Let them run `star-hub`: going on returns 9, but the answer is 3.
- **Returning the last weight when the ends never meet.** Let them run `two-islands`. The answer is minus one, not 3.

## Prerequisites

- Graphs as lists of edges, and searching outward from a vertex.
- Sorting a list by one of its fields.
- Following links until they stop, as in a linked list.
