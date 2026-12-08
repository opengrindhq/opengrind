## Pattern

Two containers used as a pipeline. Values go in one and leave from the other, and they move across only when they are needed.

## Key insight

Moving values across reverses their order, so the oldest value ends up on top of the second container. Once it is on top, it stays the next value to leave until it is removed. So values only need to move when the second container is empty, and each value moves at most once.

## Questions that lead there

1. Which value must `pop` return? Where does it sit in a container you can only add to and take from the top?
2. If you move everything across to read the bottom value, in what order do the values arrive on top?
3. Once they are reversed, do you have to reverse them again on the next call?
4. So when does a value actually need to move?
5. Once values can sit in either container, what must `empty` look at?

## Traps

- **Checking only one container in empty().** Ask: "Right after a pop, where can the values still waiting be?" Let them run `trap-leftover-after-pop`.
- **Moving values across on every read.** Ask: "If the outbox still holds a value, is a newcomer older or newer than it?" Let them run `push-between-pops`.
- **Peeking at the newest value.** Ask: "Which end of the queue does peek report?" Let them run `trap-front-not-back`.

## Prerequisites

- Stacks: push, pop, peek, and what the top means.
- Amortized analysis, at least informally: a cost that is spent once per value.
