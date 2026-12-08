## Pattern

Count what each item receives. The answer is the one item that nothing points at.

## Key insight

A team can be champion only if no edge names it as the weaker side. One pass that marks every weaker side leaves the unmarked teams. The answer is the single unmarked team, or -1 when there is not exactly one.

## Questions that lead there

1. In an edge `[a, b]`, which team is the one that can be beaten?
2. After you read one edge, which teams could still be champion?
3. How can you record that a team has been beaten without keeping every edge?
4. What decides between returning a team and returning -1?
5. Could the input contain two unbeaten teams, and what does the answer have to be then?
6. Does the order of the edges change the answer?

## Traps

- **Returning too early.** Ask: "What if a second team is also unbeaten?" Let them run `two-tops`.
- **Reading the edges backwards.** Ask: "In the edge from 3 to 2, which team is the stronger one?" Let them run `chain-four`.
- **No edges at all.** Ask: "If nobody is ever beaten, how many champions are there?" Let them run `no-edges`.

## Prerequisites

- Reading a list of pairs.
- Using a flag per team, stored in an array indexed by team number.
