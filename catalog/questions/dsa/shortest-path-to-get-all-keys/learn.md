## Pattern

A shortest-path search where a state is more than the position. Here the extra part is the set of keys held, which decides which cells can be entered.

## Key insight

The same cell with different keys is a different situation, because different locks open from there. So search over pairs of a cell and a key set. The first pair with every key gives the fewest steps.

## Questions that lead there

1. Show `question`. What may you walk through, and what must you hold first?
2. With no cleverness at all, how could you find the best route? Any route picks up the keys in some order. Show `one-order`, then step through it.
3. How many orders are there for six keys, and how many walks for each?
4. With no locks and one key, how would you find the fewest steps?
5. What if we run that search here and visit each cell once? Show `one-visit`, then step through it. Where does it get stuck?
6. The route that works comes back over the start. What is different on the second visit?
7. So what must a visit remember besides the cell? Show `key-rows` at its start. What is each row?
8. Step through `key-rows`. When does a route move to another row, and can it ever move back up?
9. Why is the first cell reached in the last row the answer?
10. How could one small number hold the set of keys? How do you test a lock against it?
11. How many pairs can there be with 900 cells and six keys?

## Traps

- **Visiting a cell once.** Ask: "Could you need to come back past the start after picking up a key?" Let them run `trap-revisit`.
- **Only counting the keys.** Ask: "Two routes reach a cell holding one key each. Are they in the same situation?" Let them run `trap-same-count`.
- **Always the nearest key.** Ask: "Two keys are equally near. Does it matter which one you take first?" Let them run `trap-nearest-key`.

## Prerequisites

- Breadth-first search on a grid.
- Bit sets: one bit for each item that can be held.
