## Pattern

Recursion on a smaller stack. Take one element off, let the same function solve the rest, then put the element where it belongs.

## Key insight

Once the rest is reversed, only the old top is missing, and its place is under everything else. A recursive helper can put it there, because each waiting call can hold one element.

## Questions that lead there

1. Show `question`. Which element must end up at the bottom, and where is it now?
2. With a second stack, how would you turn the order over? What do we have here in its place?
3. Take the top off. What job is left, and how is it like the one we started with? Show `one-move` up to the rest.
4. Suppose the rest comes back reversed. Which element is missing, and where does it go? Show the last pile of `one-move`.
5. You can only touch the top. When is a pushed element sure to be at the bottom?
6. So what must the helper do first, and where can it keep what it takes off?
7. When the helper's own call returns, what must it do with the element it holds?
8. Show `whole-run`, then step through it. Before each push, ask which call wakes and what it holds.
9. Which stack needs no work at all, and why does each function need such a case?
10. Placing one element under `k` others takes how many pops and pushes? What does that make for the whole stack?

## Traps

- **Swapping only the two ends.** Ask what happens to the elements in the middle. Let them run `four-ends-trap`.
- **Pushing the old top straight back on.** Ask where it is now, and where it should be. Let them run `increasing`.
- **A helper that never pushes back what it took off.** Ask who still holds the popped element when the call returns. Let them run `typical-five`.
- **A helper with no case for the empty stack.** Ask what it pops when nothing is left. Let them run `value-limits`.

## Prerequisites

- Recursion: a case that stops, and a call on something smaller.
- A call keeps its own variables while it waits for another call.
- The stack operations push, pop, look at the top and check for empty.
