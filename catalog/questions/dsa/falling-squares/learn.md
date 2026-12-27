## Pattern

Overlapping intervals: for each new one, take the highest value among the earlier ones it overlaps, and keep a running maximum.

## Key insight

A falling square stops at the highest top over the ground it covers, because that is the first thing it meets. Keeping each landed square's two ends and its top is enough to find that height.

## Questions that lead there

1. Show `question`. Why does the last square stop at height 3, and not at 0 or 5?
2. What would you store if you kept the height at every unit of ground? How much work is one square a million units wide?
3. What is the same for all the ground under one square? So what could you store in place of all those heights?
4. Show `one-check` at its start. The second square falls down the grey column. How do you tell, from the numbers alone, that the first square is in its way?
5. Step through `one-check`. In the last step the two squares meet at 6. Why doesn't the base change?
6. If several landed squares are in the way, which one decides where the new square stops?
7. Show `every-drop`, then step through it. Before each step, ask for the base, the new top and the height to record.
8. On the fourth square, the new top is lower than the best so far. What goes in the answer?
9. How many checks is that for 1,000 squares? Does the size of the squares matter?

## Traps

- **Counting a side that only touches.** Ask: "If one square ends exactly where the next starts, what is under the next one?" Let them run `touching-trap`, then step through the picture side-touch.
- **Recording the new square's own top.** Ask what the tallest stack is after a small square lands beside a tall one. Let them run `example-3`.
- **Keeping the last top found, not the highest.** Ask what happens when a square lies over two others of different heights. Let them run `example-3`.
- **Looking only at the square dropped just before.** Ask which square the third one lands on. Let them run `example-1`.
- **Asking only if the new left edge is inside a landed square.** A square can start to the left of one and still land on it. Let them run `example-1`.

## Prerequisites

- Loops inside loops, and a running maximum.
- Telling when two stretches of a line overlap.
