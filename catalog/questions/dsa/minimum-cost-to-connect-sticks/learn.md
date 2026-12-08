## Pattern

Repeatedly merge the two smallest items, where each merge's cost feeds into later merges.

## Key insight

A stick that gets joined early is paid for again at every later join. So the two shortest sticks should always be joined next.

## Questions that lead there

1. What does a join cost, and does the joined stick cost again later?
2. Which sticks should be joined as early as possible?
3. Each round, which two sticks are the best pair to join?
4. How do you get those two quickly, without sorting every round?
5. What do you push back after a join, and when do you stop?

## Traps

- **Joining in the order given.** Ask: "What does a short stick at the end of the list cost?" Let them run `trap-in-order`.
- **Joining the two longest.** Ask what the long sticks cost in later joins. Let them run `trap-biggest-first`.
- **Forgetting the joined stick.** Ask what is left after a join. Let them run `typical-seven`.

## Prerequisites

- Heaps, and what a min-heap gives you.
- Thinking about a greedy choice and why it is safe.
