## Pattern

Two stacks that together act as a queue. Values go in on one and leave from the other, and they move across only when the second is empty.

## Key insight

Moving a stack onto another reverses it, so the oldest value ends up on top. It can stay that way. Newer values wait in the first stack until the second is empty, so each value moves at most once.

## Questions that lead there

1. Show `question`. Which value must the first `pop` return? Where does it sit in a stack?
2. You have a second stack. How could you reach the value at the bottom? Show `flip`, then step through the first `pop`.
3. Which value lands on top of the helper, and why that one?
4. Now step through the second `pop` in `flip`. Which work is being done again?
5. How much does each read cost? Show `every-read`, then step through it.
6. Once the values are flipped, do you have to move them back?
7. If they stay, where should a new value go? Show `two-stacks`, and step to `push(3)`.
8. So when is it safe to move values across? Step through the rest of `two-stacks`.
9. What goes wrong if you move them earlier? Show `refill-trap`.
10. How many times can one value move? What does that say about a long run of calls?

## Traps

- **Moving values across on every read.** Ask: "If the outbox still holds a value, is the newcomer older or newer than it?" Let them run `push-between-pops`, then step through the picture of moving the inbox too early.
- **Checking only one stack in empty().** Ask: "Right after a pop, where can the values still waiting be?" Let them run `trap-leftover-after-pop`.
- **Peeking at the newest value.** Ask: "Which end of the queue does peek report?" Let them run `trap-front-not-back`.

## Prerequisites

- Stacks: push, pop, peek, and what the top means.
- Queues: the first value in is the first out.
- Adding up the cost of a whole run of calls, at least informally.
