## Pattern

One depth-first walk, with a stack of the vertices that have no group yet, and a low value for each vertex that says how far back its part of the walk can get. This is Tarjan's algorithm.

## Key insight

When a vertex finishes and its part has no edge back to an earlier waiting vertex, it is the first one reached in its group. Everything above it on the stack can get back to it, so the stack down to that vertex is the whole group.

## Questions that lead there

1. Show `question`. Pick two vertices. How would you decide whether they belong to the same group?
2. Vertex 1 has an edge to 3. Why is that not enough?
3. How would you find every group with no cleverness at all? Show `both-ways`, then step through it. Before each step, ask which vertices will be true in both the row and the column.
4. How much work is that for 5,000 vertices and 100,000 edges?
5. Now walk the graph once, going deeper first. When you meet an edge to a vertex you came through, what have you found?
6. Suppose each vertex gets a number when it is first reached. What single number could a vertex keep to say how far back its part can get?
7. Show `one-walk`, then step through it. At each new vertex, ask what its low starts as. At each finished vertex, ask which two numbers to compare.
8. Vertex 2 finishes with low 0 and number 3. Why does it stay on the stack?
9. Vertex 0 finishes with its low equal to its number. Who is in its group, and how do you know each of them can get back?
10. Vertex 4 has an edge to 3, which has a smaller number. Why must 4 ignore it?

## Traps

- **Ignoring directions.** Ask whether a chain of one-way edges is one group. Let them run `one-way-chain`.
- **Counting how often a walk has to start again.** Ask: "The walk arrived at a vertex. Does that prove it can come back?" Let them run `diamond`.
- **Counting an edge into a finished group as a way back.** Ask what a vertex can learn from a group that has already closed. Let them run `feeder-cycle`.
- **Popping a group without clearing the flags.** Ask what `on_stack` says about a vertex that has left. Let them run `feeder-cycle` again.

## Prerequisites

- Depth-first search on a directed graph.
- Stacks, and taking several items off one at once.
- Keeping a minimum over the results of the calls made.
