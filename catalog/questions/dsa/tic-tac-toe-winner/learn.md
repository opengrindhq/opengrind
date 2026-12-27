## Pattern

A two-player game searched to the end with minimax: X takes the highest score, O takes the lowest, and the scores come up from finished boards.

## Key insight

A finished board has a score by the rules. Any other board is worth the best score among the boards one move later, best for whoever is moving. So a move for X is worth only what O's strongest reply leaves.

## Questions that lead there

1. Show `question`. X to move. Which square would you take, and why?
2. Now suppose X takes the bottom left instead. What would O do? What if O played somewhere else?
3. So what decides how good a move is, the board it leaves or the reply to it?
4. On which boards do you know the score without looking any further?
5. Show `games` at its start. Which of these boards can you score right away?
6. Step through `games`. Stop at the first board where O moves. It has a losing line and a draw below it. Which one counts, and why?
7. At the second board where O moves, X could still win. Why is that board only a draw?
8. At the top, who is choosing? Which score do they take?
9. One function can answer every board here. What does it need to be told besides the board?
10. After trying a move, what must happen to the board before the next one is tried?
11. Two moves both score 1. Which does the question want? Show `ties`, then step through it.
12. How many orders of play are there from an empty board, at most?

## Traps

- **Hoping O makes a mistake.** Taking the highest score on O's turns too makes the bottom middle look like a win. Ask: "Would O really play there?" Let them run `example-1`.
- **Looking only one move ahead.** Win now, else block, else take a corner. Ask what happens when nobody has a threat yet. Let them run `centre-start`.
- **Taking the quick win.** A win now and a win later both score 1, so the smaller row decides. Let them run `double-threat-left`.
- **Replacing the best move on an equal score.** Ask which of two equal moves is met first. Let them run `empty-board`.
- **Leaving the tried move on the board.** Ask what the next try would see. Let them run `empty-board`.
- **Checking for a full board before a finished line.** Ask what the last move can do. Let them run `one-move-left`.

## Prerequisites

- Recursion that tries every choice and undoes it.
- Checking the eight lines of a 3x3 board.
