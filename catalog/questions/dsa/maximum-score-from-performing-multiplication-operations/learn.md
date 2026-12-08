## Pattern

Choose from both ends, and remember the best score for each state the choices lead to.

## Key insight

After some turns, the values left form one block, and the block is fixed by how many were taken from the front. Routes that reach the same count share the same future, so only the best score per count matters.

## Questions that lead there

1. How many choices does each turn have? How many orders of choices is that in total?
2. After t turns, which values are still available? Is it one block or several?
3. What single number tells you where that block is?
4. Two routes with the same number from the front: do they face the same choices later?
5. How many states are there at each turn, and how do they connect to the previous turn's states?

## Traps

- **Taking the bigger end.** A negative multiplier turns a small value into a big score. Let them run `sign-trap`.
- **Taking the bigger product now.** A small gain today can cost a big multiplier later. Let them run `greedy-product-trap`.
- **Trying every order of ends.** It is right on small inputs and far too slow on large ones. Let them run `large-random-max`.

## Prerequisites

- Recursion over a choice at each step, and memory of results already computed.
- Filling a table one row at a time, so only the previous row is needed.
- Indexing from both ends of a list.
