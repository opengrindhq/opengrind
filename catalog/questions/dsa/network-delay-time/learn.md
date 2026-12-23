## Pattern

Dijkstra's algorithm: settle the node with the smallest known time, then try its links.

## Key insight

No link takes less than 0. So any other way into the waiting node with the smallest known time arrives at the same time or later. That time is final. Settle the node, try its links once, and repeat. The largest settled time is the answer.

## Questions that lead there

1. Show `question`. When does each node get the signal? Which route to node 2 is faster?
2. Suppose you write down the best time known for each node. When does a link let you lower one?
3. Is trying every link once enough? Show `passes`, then step through it. Why does node 3 change three times?
4. How many links can a fastest route need when there are `n` nodes? So how many passes are enough?
5. What work was wasted there? When would you like to pass a node's time on?
6. Is a node's first time final? Show `first-time`, then step through it.
7. Look at the start of `settle` and take the first step. Two waiting nodes have times, 8 and 2. Which one can't fall any more, and why?
8. What happens to the other nodes' times when a node is settled? Step through the rest of `settle`.
9. What tells you that some node never gets the signal?

## Traps

- **Taking the fewest links.** A route with more links can be faster. Let them run `trap-fewest-hops`.
- **Reading links backwards.** Each link carries the signal one way only. Let them run `trap-direction`.
- **Returning the time of the last label.** The slowest node can be any node. Let them run `latest-not-last-label`.
- **Forgetting nodes with no time.** Ask what their list holds for a node with no way in. Let them run `node-with-no-way-in`.

## Prerequisites

- Graphs given as lists of outgoing links.
- Finding the smallest value in a list, and what a scan costs.
