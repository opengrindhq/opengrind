## Pattern

Breadth-first search on a graph nobody hands you. Each square is a node, and each knight jump is an edge.

## Key insight

The search numbers squares in order of their move count. So the first number a square gets is its fewest moves, and no square needs a second visit. A box around the origin and the target keeps the endless board finite.

## Questions that lead there

1. Show `question`. Which squares can the knight reach in one move? Why does the square right beside it take 3?
2. How would you find the answer with no cleverness at all? How many sequences of three jumps are there?
3. Two sequences end on the same square, one after 2 jumps and one after 4. Is the longer one worth going on from?
4. So which squares should each round go on from? Show `rounds`, then step through it.
5. A square is still blank after the second round. What does that tell you about it?
6. These rounds spread in every direction. Which squares could we leave out?
7. How can one list of waiting squares keep the rounds in order? Show `one-square`, then step through it.
8. How much room does the box need around the origin and the target? Show `narrow-box`, then step through it.

## Traps

- **Halving the longer distance.** Ask whether a jump can gain two squares on both axes at once. Let them run `diagonal-run`.
- **Making the box too narrow.** Ask whether the shortest route could leave the box and come back. Let them run `step-over` with one square of room: it returns 5, not 3.
- **Fitting the box exactly round the origin and the target.** For a target straight to the right, that box is one row high. Ask which jumps stay inside it. Let them run `edge-of-range`.
- **Numbering a square when it leaves the queue.** Ask how many squares could add it before then. The answer stays right, but the same squares are queued many times.

## Prerequisites

- Queues: adding at one end and removing from the other.
- Coordinates that can be negative, and shifting them to index a list.
