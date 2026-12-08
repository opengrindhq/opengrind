## Pattern

A set of moves that each change two linked values, where the best total needs the changes that gain, with one repair if the count of changes is wrong.

## Key insight

Each move changes two linked nodes, so the total number of changed nodes is always even. Take the better value at every node, then undo the cheapest change if that count comes out odd.

## Questions that lead there

1. Work out the two-node tree by hand. Each node ends up changed or unchanged, giving four combinations. Which of them can you reach?
2. Pick one node. Does XOR with k raise its value or lower it?
3. If every node took its better value, what is the total? Is that total reachable?
4. How many nodes does one move change?
5. So what can you say about the number of nodes that end up changed?
6. If that number is odd, which single node should you change back, and what does it cost?

## Traps

- **Taking every gain.** Ask how many nodes one move changes. Let them run `two-nodes-one-gain`.
- **Looking for the cheapest give-back among gains only.** Ask whether a losing node could be cheaper to change. Let them run `cheap-loss-trap`.
- **Forcing a change when no node gains.** Ask what the best choice is when every XOR would lower its value. Let them run `all-equal-losses`.
- **Zero values.** A zero that gains is still a gain. Let them run `zeros-three-gains`.

## Prerequisites

- XOR and how it flips bits.
- Trees and connected graphs: any two nodes can be reached from each other.
- Greedy choices with a repair step, argued by a small exchange.
