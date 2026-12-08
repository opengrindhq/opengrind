## Pattern

Simulate one data structure with another that has different rules, and make the simulation give the right answer at the moment it is asked.

## Key insight

A queue returns the oldest value, and a stack returns the newest. If each push leaves the newest value at the front of the queue, pop and top can just read the front. The cost is paid on push instead.

## Questions that lead there

1. When you pop from a stack, which value comes back? Which value does a queue return?
2. Where is the newest value in the queue after a push? Where would you like it to be?
3. If the older values are already in the queue, how can they end up behind the new value?
4. After a pop, is the value the top used to be still the top? What must top read now?

## Traps

- **Returning the oldest value.** Ask which value a queue gives back first. Let them run `trap-fifo`.
- **Keeping the last push as the top.** Ask what is on top after a pop. Let them run `trap-stale-top`.
- **Rotating the wrong number of times.** Ask how many older values must move to reach the front. Let them run `typical-mixed`.

## Prerequisites

- Stacks and queues, and what each one returns first.
- Classes with methods that keep state between calls.
