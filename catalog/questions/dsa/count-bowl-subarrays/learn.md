## Pattern

A monotonic stack finds the nearest taller wall on each side of every wall. Each bowl is then counted once, by the tallest wall inside it.

## Key insight

A wall can be the tallest one inside at most one bowl, because that bowl's ends must be its nearest taller walls. So the answer is the number of walls with a taller wall on both sides.

## Questions that lead there

1. Show `question`. Which runs of walls here are bowls?
2. To check one pair of ends, do you need every wall between them, or only one of them?
3. How would you count the bowls with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 100,000 walls?
5. Look at the two bowls. Which wall is the tallest inside each one?
6. Pick one wall and call it the tallest inside. Could an end be closer than its nearest taller wall? Could it be further away?
7. So how many bowls can one wall give? Show `one-per-wall`, then step through it.
8. Going left to right, which earlier walls does a new wall tell something to?
9. In what order of height do the waiting walls stand? Show `waiting-walls`, then step through it.
10. When a wall comes off, where do you read its nearest taller wall on the left?

## Traps

- **Only short bowls.** Checking runs of three and four walls misses longer ones. Let them run `wide-bowl`, where the whole row is a bowl.
- **Comparing only with the walls next door.** The nearest taller wall may be further away. Let them run `example-1` and ask about the 5.
- **Counting every wall that comes off the stack.** It met a taller wall on its right, but it also needs one on its left. Let them run `rising`.
- **Counting two neighbours as a bowl.** Nothing stands between them. Let them run `two-values`.

## Prerequisites

- Arrays and loops.
- A stack: adding to and removing from one end.
- Keeping a running maximum.
