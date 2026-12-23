## Pattern

Build one structure out of another that gives values back in a different order, and choose which call pays to fix the order.

## Key insight

A queue gives out its oldest value, and a stack must give out its newest. If each push moves all the older values behind the new one, the queue is always newest first. Then pop and top only use the front.

## Questions that lead there

1. Show `question`. Which value must the first `pop` return? Which value would a plain queue give back?
2. After pushes of 4, 6 and 9, where does 9 sit in the queue? What is in its way?
3. You have a second queue. How could you reach 9? Show `move-aside`, then step through the first `pop`.
4. Are the older values still in order after they cross? Why does that matter?
5. Step through the rest of `move-aside`. Which value moves on every read? What does one read cost?
6. In what order would the queue have to be, for `pop` to just take the front?
7. A new value can only join at the back. With one queue, how could the older values end up behind it? Show `rotate`, and step through the push of 9.
8. How many values have to move on a push? What happens if you move one more?
9. Is the queue still newest first after a pop? Step through the rest of `rotate`.
10. What if `top` returned a saved copy of the last push? Show `stale-top`.
11. Which call pays in each version? When would you pick the first one?

## Traps

- **Returning the oldest value.** Ask which value a queue gives back first. Let them run `trap-fifo`.
- **Keeping the last push as the top.** Ask what is on top after a pop. Let them run `trap-stale-top`, then step through the picture of the saved top.
- **Rotating the wrong number of times.** Ask how many older values must go behind the new one. Let them run `typical-mixed`.

## Prerequisites

- Stacks and queues, and what each one returns first.
- Classes with methods that keep state between calls.
