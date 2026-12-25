## Pattern

Each member points at exactly one other. Split the picture into rings and the lines that feed into them, then measure each part once.

## Key insight

A ring of three or more fills a table alone. A pair who like each other has a free side on each member, so it brings its longest line on both sides. Those chains share one table, so pairs add up. Removing the members nobody likes, one after another, measures every line in a single pass.

## Questions that lead there

1. Show `question`. If member 1 sits down, who else has to sit?
2. Keep following favorites from one member. What must happen in the end?
3. In a ring of three, who sits on each side of a member? Is there room for a fan?
4. And in a pair who like each other? Who could sit on the free side, and who next to them?
5. Two pairs, each with fans. Can they share a table? Show `one-table`.
6. How would you measure the rings and lines with no cleverness? Show `walks`, then step through it.
7. Which steps did the walk from 7 repeat? What would that cost for one line of 100,000?
8. Whose line can never get any longer? What could that member tell their favorite?
9. When is the favorite's own line final? Show `remove`, then step through it.
10. Who can never be removed? Show `read-rings`, then step through it. Why does one score take the best and the other add?

## Traps

- **Forgetting pairs.** Ask: "What sits beside the pair, and who likes them?" Let them run `pair-with-tails`.
- **Counting only one side of a pair.** Ask: "Does the other member have fans too?" Let them run `tails-both-sides`.
- **Keeping only the best pair.** Ask: "Can two separate pairs sit at the same table?" Let them run `pairs-beat-ring`.
- **Adding up all the fans of a member.** Ask: "How many seats are free beside them?" Let them run `star-into-pair`.
- **Adding fans to a big ring.** Ask: "Which seat would the fan take?" Let them run `chain-into-ring`.
- **Adding the ring to the pairs.** Ask: "Where would you cut the ring open?" Let them run `ring-beats-pairs`.

## Prerequisites

- Graphs as arrows between nodes, and following them step by step.
- Counting the arrows into each node and removing the nodes with none (topological sort).
