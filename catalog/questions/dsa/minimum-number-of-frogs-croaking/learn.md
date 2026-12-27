## Pattern

A state machine, a fixed set of stages with one way forward, where we count how many frogs are at each stage.

## Key insight

Frogs waiting for the same letter can be swapped, so only their number matters. The answer is the most frogs that are mid-call at one moment.

## Questions that lead there

1. Show `question`. Which letter must a frog print first, and which can it print right after that?
2. When can the frog that printed one `k` print a later `c`?
3. How would you give out the letters by hand, one at a time? Show `timetable`, then step to the second `c`.
4. Why did that `c` need a new frog? Could any other plan have avoided it?
5. Step on to the `o` that both frogs are waiting for. Does it matter which one prints it?
6. So what do you need to remember about the frogs, if not which one is which?
7. What does each letter do to the four counts? Show `stages`, then step through it.
8. Which number in the picture is the answer, and why not the last one?
9. The string ends and a frog is still mid-call. What do you return? Show `cut-short`.
10. An `o` comes first, before any `c`. What should happen? Show `too-early`.

## Traps

- **Counting every c as a new frog.** Ask what the first frog does after its last letter. Let them run `repeat-one-frog`: that count says three, and one frog is enough.
- **Looking only at the first and last letter of a call.** Ask who printed the first letter of `out-of-order-start`. The picture `too-early` shows the count missing it.
- **Forgetting the check at the end.** Let them run `example-2`, where the last call is cut short.
- **Returning the total left at the end.** For a good string it is always zero. Let them run `single-call`.

## Prerequisites

- Reading a string one letter at a time.
- Keeping a few counts in an array, and the largest value seen so far.
