## Pattern

Put both lists in order, then cut the robots into blocks, one block for each factory. A table keeps the least total for each number of robots repaired so far.

## Key insight

Uncrossing two walks never makes the total larger. So with everything in order along the road, each factory repairs a block of neighbours or nobody.

## Questions that lead there

1. Show `question`. Why can't every robot just walk to its nearest factory?
2. How would you find the best plan with no cleverness at all? Show `every-plan`, then step through it.
3. Look at the two orange boxes. What did we do twice?
4. Let each robot in turn grab the nearest factory with room. Show `nearest-first`, then step through it. What do you notice about the walks of robots 5 and 6?
5. Call those walks crossed: the robot further left goes to the factory further right, and the other way round. If they swap factories, can the total ever get larger?
6. So with no walks crossed, can a factory skip a robot that stands between two of its own?
7. Then what is left to decide for each factory?
8. Suppose you know the least walking for the first one, two or three robots. What does one more factory add? Show `blocks`, then step through it.
9. Why does an impossible box have to say ∞ and not 0?

## Traps

- **Nearest factory first.** Ask: "What does the first robot take away from the second?" Let them run `trap-nearest-first`.
- **Ignoring the room.** Ask: "How many robots can the factory at 1 actually repair?" Let them run `trap-ignore-limits`.
- **Sorting only the robots.** Ask which factory comes first along the road. Let them run `unsorted-factories`.
- **Filling the row you are reading.** Ask: "Could one factory take two blocks this way?" Let them run `trap-ignore-limits`.
- **Starting every box at 0.** Ask: "With no factory open yet, can one robot be repaired for free?" Let them run `lone-robot`.

## Prerequisites

- Sorting a list of pairs by one field.
- Filling a table one row at a time, where each row uses the row before it.
- Seeing that a greedy choice can use up room that a later choice needed.
