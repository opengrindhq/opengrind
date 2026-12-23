## Pattern

Backtracking: build an answer one choice at a time, and undo each choice to try the next one.

## Key insight

Each place in the ordering takes one of the values still free. Trying each free value in turn, and putting it back before the next, visits every ordering exactly once. One shared list is enough.

## Questions that lead there

1. Show `question`. How many orderings do three values have? How do you know none is missing?
2. Say you have every ordering of two values. Where can a third value go? Show `every-slot`, then step through it.
3. Take the newest value out of one of the six. Which ordering do you get? So can two parents make the same ordering?
4. What does this keep in memory at each step? Could one list do the job?
5. Fill one list a place at a time. Which values are free for the first place? For the second?
6. The list is full and saved. What must change before the next ordering? Show `take-and-put-back`, then step through it.
7. Why save a copy, and not the list itself?
8. With three values, how far back do you go after each full ordering? Show `choice-tree`, then step through it.
9. How many lines leave the first box, each box after it, and each box after that? So how many orderings do `n` values have?

## Traps

- **Only rotating the list.** Ask: "How many rotations does a list of three values have, and how many orderings?" Let them run `three-trap`.
- **Swapping without swapping back.** Ask what the list looks like after a recursive call returns. Let them run `four-trap`.
- **Saving the list itself.** Ask what the saved entry shows once the last value is put back. Let them run `example-2`.
- **Missing the last slot.** When inserting, a new value may also go after every other value. Ask how many slots an ordering of two values has. Let them run `example-2`.

## Prerequisites

- Recursion, and how a call returns to its caller.
- Adding to the end of a list and taking the last item off.
