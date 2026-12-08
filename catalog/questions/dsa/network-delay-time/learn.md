## Pattern

Settle the node you can reach soonest, then let it pass the signal on.

## Key insight

Times are never negative, so the node with the smallest known time cannot be reached sooner by any later route. Settle it, pass its time along its links, and repeat. The last settled time is the answer.

## Questions that lead there

1. What is the earliest time the signal can reach a node other than the start? Is the fewest links always the answer?
2. Given the times you already know, which node could the signal reach next?
3. Why can the node with the smallest known time not get any smaller later?
4. What happens to the other nodes' times when a node is settled?
5. What tells you that some node will never get the signal?

## Traps

- **Taking the fewest links.** A route with more links can be faster. Let them run `trap-fewest-hops`.
- **Reading links backwards.** Each link carries the signal one way only. Let them run `trap-direction`.

## Prerequisites

- Graphs given as lists of outgoing links.
- Finding the smallest value in a list, and how many rounds a scan takes.
