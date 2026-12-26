## Pattern

Simulation with one pointer: read the stream in order, and keep a pointer at the target value wanted next.

## Key insight

The stream and the target only go up. So a number either is the value wanted next and stays, or it is never wanted and is popped at once. The last target value is where the moves end.

## Questions that lead there

1. Show `question`. The target starts at 2. Can you get to 2 without pushing 1?
2. What must happen to 1 after that? What would go wrong if it stayed?
3. How could you decide whether a number stays by searching the whole target? What would that cost?
4. The stream and the target both go up. Which one target value do you need to look at?
5. After a number stays, which value do you look at next?
6. Which numbers are on the stack at any moment? So do you need to keep a real stack?
7. Show `walk`, then step through it. Before each step, say which moves it will add.
8. Which number is the last one you read? What about the 5 in the stream?
9. What if the code read every number up to `n`? Show `read-on`, then step through it. Is the stack wrong, or the list of moves?
10. How many moves can the list hold at most?

## Traps

- **Reading the whole stream.** The stack ends up right, but the list has extra moves. Ask when the stack first equals the target. Let them run `run-to-n-trap`.
- **Adding no move for a number that isn't wanted.** It still has to be pushed and popped to reach the next one. Ask how they got past 1. Let them run `skip-one-trap`.
- **Stopping one number early.** A loop that ends before the last target value never pushes it. Ask which number the loop reads last. Let them run `single-keep`.

## Prerequisites

- Stacks: push, pop, and which number is on top.
- Walking a sorted list with one pointer.
