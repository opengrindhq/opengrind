## Pattern

Each node points at exactly one other node. Split the graph into the rings it forms and the lines that feed into them, then handle each part on its own.

## Key insight

Members nobody likes can always be seated, so they can be peeled off first. What is left is rings. A ring of three or more seats only as a whole. A pair who like each other can also take the lines of fans that feed into each of them, so a pair can beat the longest ring. Each pair with its fans is a straight chain, and chains join end to end around one table, so all the pairs add up.

## Questions that lead there

1. If every member has one favorite, what do you reach by following favorites from one member?
2. Which members can always be seated, whatever the rest do?
3. How could you carry the length of a line of fans from one member to the next, in a single pass?
4. When two members like each other, what other seats can they bring along?
5. Can fans on both sides of a pair all sit at once?

## Traps

- **Forgetting the pair's fans.** Ask: "What sits beside the pair, and who likes them?" Let them run `pair-with-tails`.
- **Counting only one side of a pair.** Ask: "Does the member on the other side have fans too?" Let them run `tails-both-sides`.
- **Keeping only the best pair.** Ask: "Can two separate pairs sit at the same table?" Let them run `pairs-beat-ring`.

## Prerequisites

- Graphs as lists of edges, and following edges step by step.
- Counting in-degrees and removing nodes with none (topological sort).
