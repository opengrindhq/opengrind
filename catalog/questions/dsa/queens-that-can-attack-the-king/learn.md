## Pattern

Simulation on a grid: start at one square and walk each direction, square by square, until something stops the walk.

## Key insight

In each direction from the king, only the first queen can attack. It blocks every queen behind it, so the walk can stop there and no two queens are ever compared.

## Questions that lead there

1. Show `question`. Which queens share a row, a column or a diagonal with the king?
2. How can you tell from two squares alone that they are on one diagonal?
3. Is every queen that lines up an attacker? Show `lines-up`, then step through it to the last queen.
4. How would you repair that check? How many pairs of queens might you compare on a full board?
5. Now stand on the king's square and look down and left. Which queen do you meet first?
6. What does that queen do to everything behind it?
7. So when can you stop looking in one direction? What else can stop you?
8. How many directions are there, and how can one pair of numbers describe each? Which pair must you skip? Show `walks`, then step through it.
9. How do you ask quickly whether a square holds a queen?
10. How many squares can the eight walks visit, however many queens there are?

## Traps

- **Reporting every queen that lines up.** Ask: "What stands between the king and the second queen?" Let them run `queen-behind-queen`.
- **Walking on after the first queen.** Ask: "You found a queen. What does the next pass of the loop do?" Let them run `row-block`.
- **Losing a diagonal.** Ask: "Can the row go up while the column goes down?" Let them run `far-anti-diagonal`.
- **Ending every walk at the first queen found.** Ask: "Does a queen on the right change what can attack from below?" Let them run `corner-king-three`.

## Prerequisites

- Squares on a grid as a row number and a column number.
- A set, and asking whether it holds an item.
- A loop that stops at the edge of a grid.
