## Pattern

Breadth-first search on a board: visit squares in order of rolls, so the first visit to a square is by the fewest rolls.

## Key insight

Every roll costs the same. A queue hands out squares in order of how many rolls they took. So the first square to reach a new one gives it the smallest number it can have.

## Questions that lead there

1. Show `question`. Which way do the square numbers run in each row, and where is square 1 in the input?
2. Square 4 on a three by three board: how many rows up is it, and which way does that row run? Show `numbering`, then step through it.
3. How would you find the fewest rolls with no cleverness at all? How many sequences are there after ten rolls?
4. Two different sequences of rolls end on the same square. What do you still need to remember about them?
5. From square 1, where can one roll leave you? Count the ladder and the snake.
6. In what order should we visit squares, so that the first visit is always by the fewest rolls?
7. What could hold the squares that are waiting, so the ones with fewer rolls come out first? Show `rounds`, then step through it.
8. A square already has a number. Can a later square ever give it a smaller one?
9. A ladder ends on a square that starts a snake. Where do you stand after that roll? Show `one-jump`, then step through it.
10. How do you know that the last square can't be reached at all?

## Traps

- **Following a second snake or ladder.** Ask: "The ladder used this roll's jump. Is there one left?" Let them run `chained-jumps`.
- **Treating a snake as a choice.** Ask: "Does the rule let you stay on a square that starts a snake?" Let them run `optional-jumps`.
- **Forgetting that rows change direction.** Ask which cell holds square 4 on a three by three board. Go back to the numbering picture.
- **Marking the square you land on, not the one you end on.** Ask what happens if a ladder later brings you to a square that starts a snake.
- **Rolling past the last square.** Ask how far you can move from the square just before the last one.

## Prerequisites

- Queues: adding at one end and removing from the other.
- Grids as a list of rows, and division with a remainder.
