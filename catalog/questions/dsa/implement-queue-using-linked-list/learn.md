## Pattern

A linked list with a name for each end: add at the back, take from the front.

## Key insight

A queue is only ever changed at its two ends. With just the front named, a push has to walk to the back. Keep a second name, `tail`, for the back node, and no call walks. When the last value leaves, both names must be cleared.

## Questions that lead there

1. Show `question`. After the first pop, which value is at the front, and why that one?
2. Suppose each value sits in a node that links to the next, and the object names only the front. Show `walk-end`, then step to `pop()`. How much work was that?
3. Go back to `push(6)` in `walk-end`. How did the call find the back?
4. With a thousand values in the queue, how many nodes would each push pass?
5. The walk always ends at the same place: the last node. What could the object remember, so that it never walks?
6. Show `both-ends`, then step to `push(8)`. Which link is made, and which name moves?
7. Step to `pop()` in `both-ends`. Why does `tail` stay where it is?
8. Now pop the only value in a queue. Where is `head`, and where is `tail`?
9. Show `left-behind`, then step to `push(6)`. Why can no pop find the 6?
10. What should `pop` do when `head` runs out of nodes? Show `cleared`, then step through it.
11. Could the front be at `tail` instead? What would a pop there need?

## Traps

- **Leaving tail on a popped node.** Ask: "The queue is empty. What is tail on?" Let them run `refill-after-empty`.
- **Moving tail before linking.** Then the old back node never gets its link. Ask: "After tail moves, who still knows the old back node?" Let them run `example-1`.
- **Taking from the back.** That gives the newest value, as a stack does. Ask: "Which value has waited longest?" Let them run `increasing-run`.
- **Popping an empty queue without a check.** Ask: "What does your code read when there is no node?" Let them run `empty-pop`.
- **Treating a value of 0 as an empty queue.** Ask: "Is there a node, or is its value 0?" Let them run `zero-value`.

## Prerequisites

- Singly linked nodes: a value and a link to the next node.
- Writing a class whose calls share fields.
- What constant time per call means.
