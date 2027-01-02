## Pattern

Counting graphs on numbered vertices by fixing one vertex and the size of the component it is in, with a table that builds from smaller sizes.

## Key insight

Every graph has exactly one component that holds vertex 1. Choose its members, connect them, and what is left is a smaller count of the same kind.

## Questions that lead there

1. Show `question`. Which edges were deleted in the second drawing, and can you find another set that leaves two pieces?
2. How would you count the sets with no cleverness at all? Show `every-set`, then step through it. Why is the first box crossed out?
3. Each new edge doubles the sets. How many edges do 100 vertices have?
4. Choosing what to delete is choosing what stays. How many graphs on 4 numbered vertices are there in all?
5. Some of those are split. Vertex 1 cannot reach everyone. What sizes can its piece have?
6. Say vertex 1's piece has 2 of the 4 vertices. How many ways are there to pick its partner? To join the piece? To join the other two?
7. Must the others be connected? Show `connected`, then step through it. Ask for each product before the step shows it.
8. Now we want exactly 2 pieces. Once vertex 1's piece is split off, how many pieces must the others make?
9. Show `pieces`, then step through it. Ask which boxes the last step reads.
10. What is left to do when `k` is 1?

## Traps

- **Keeping the untouched graph.** When k is 1, the full graph is connected but deletes nothing. Let them run `k1-four-trap`: it gives 38, not 37.
- **Picking the piece from all the vertices.** Ask: "A graph has two pieces. How many times did you count it?" Let them run `five-two`: it gives 460, twice the answer.
- **Making the others connected too early.** In the first count the others may be joined in any way. Taking away only the ones where they are connected leaves too many. Let them run `k1-four-trap`: it gives 40.
- **Counting by the number of edges left.** Keeping n − k edges is not the same as leaving k pieces, because edges can close a cycle. Let them run `five-three`: it gives 45, not 55.

## Prerequisites

- Connected components of a graph.
- Counting the ways to choose a few things from many.
- Filling a table from smaller answers.
- Adding, subtracting and multiplying modulo `m`.
