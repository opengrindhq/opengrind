## Pattern

A greedy choice that holds digits on a stack until it is safe to write them.

## Key insight

A digit followed by `D` can't be written until the smaller digits after it are set aside. So hold the digits 1 to n + 1 on a pile, in order. An `I`, or the end of the pattern, ends the run of `D`s. Then the pile is emptied from the top, and the digits come off falling. Each position gets the smallest digit that still leaves enough smaller ones for the `D`s after it.

## Questions that lead there

1. Show `question`. What does each letter say about two neighbouring digits?
2. If every letter were `I`, what would the smallest string be?
3. For the pattern `DDI`, can the string start with 1? With 2? Show `search`, then step through it.
4. What do all the dead ends have in common?
5. How many smaller digits must follow a digit that has two `D`s after it?
6. While the letters say `D`, what could you do with a digit instead of writing it? Show `pile`, then step through it.
7. Which held digit has to be written first? When may the pile be emptied?
8. Why could no position hold a smaller digit? Show `runs`, and stop where the run of `D`s ends.
9. What happens to the held digits when the pattern runs out? Show `lost-end`, then step through it.
10. Would one swap of neighbours for each `D` do the same job? Show `one-swap`, then step through it.
11. Why are the digits 1 to n + 1 enough?

## Traps

- **Forgetting the last run.** Ask: "What happens to the digits still held when the pattern runs out?" Let them run `ends-in-d`.
- **Swapping neighbours.** Ask: "After the swap for the second D, does the first D still hold?" Let them run `dd-then-i`.

## Prerequisites

- Reading a string one position at a time.
- A list used as a stack: adding and taking off at the end.
- Comparing two strings of the same length from the left.
