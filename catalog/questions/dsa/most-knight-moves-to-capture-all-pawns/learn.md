## Pattern

A two-player game scored from the end (minimax), with one table entry for each set of pawns left and each knight cell. The set is kept as a bitmask, and the trips are measured first with breadth-first search.

## Key insight

What is still to come depends only on which pawns are left and where the knight stands. The order of the earlier captures doesn't matter, so each such pair is worked out once. Ada keeps the largest total and Ben the smallest.

## Questions that lead there

1. Show `question`. B is right beside the knight. How many moves does the knight need to get there?
2. How would you find the fewest moves to every cell at once? Show `rounds`, one round at a time.
3. From which cells do you need that search?
4. The longest first trip is to C. Should Ada open with it? What does she have to think about besides the trip?
5. Show `every-order`, then step through it. In a blue box, which total does Ben keep, and why?
6. How many orders do 15 pawns have?
7. Show `same-rest`. Two orders have led to the same place. What do they still have in common, and what no longer matters?
8. So which two facts name a position? How do you know whose turn it is from them?
9. How could you write down the pawns left as one number? What happens to that number when a pawn is taken?
10. In what order can you fill the entries, so that the ones you need are ready? Show `pawn-sets`, then step through it.
11. How many entries are there for 15 pawns, and how much work is each?

## Traps

- **Letting Ben take the largest total too.** Ask which pawn Ben wants when he counts the moves. Let them run `trap-spread`.
- **Picking by the trip alone.** Ada takes the farthest pawn and Ben the nearest. Ask what the pick leaves for the next player. Let them run `example-4`.
- **Measuring each trip from the start.** Ask where the knight is after a capture. Let them run `pair-across`.
- **Reading the turn from the pawns left.** An odd number left means Ada only when the game began with an odd number. Ask how many pawns are gone. Let them run `example-1`.
- **Guessing the moves from the distance.** Near a corner some jumps leave the board, so a trip can be longer than the same trip in the middle. Ask how many moves (0, 0) to (1, 1) takes.

## Prerequisites

- Breadth-first search on a grid.
- Recursion that tries every choice.
- Bits of a number: testing one and clearing one.
