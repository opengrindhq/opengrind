## Pattern

Retrograde analysis: settle the positions of a game backwards from the finished ones, with a breadth-first search and a count of open moves.

## Key insight

One good move settles a position as a win at once. A position is lost only when every one of its moves is known to lose, so count the open moves down to zero. Moves can be undone, so each settled position leads straight to the ones it may settle next.

## Questions that lead there

1. Show `question`. The mouse moves first. Who gets to the food, and why?
2. Would it be enough to compare how many moves each animal needs? Show `race` and step through it.
3. What do you need to know to say who wins from here? Does it matter how they got here?
4. So a position is three things. How many positions can an 8 by 8 grid have?
5. Which positions are over before anyone moves, and who has won each?
6. Show `two-rules` with only the two positions. In the first tree, one move ends on the food. What does that settle?
7. In the second tree, one cat move is bad. Is the position settled? What are you waiting for?
8. How could you use those two rules to fill in every position? Show `sweeps`, then step through it.
9. How many positions did the last sweep look at, and how many did it change?
10. When a position has just been settled, which other positions could change because of it? How do you find them?
11. How could you tell, cheaply, that the last open move has just gone bad?
12. Show `backwards` and step through it. Why was the start the last one to settle?
13. Take the grid `F#M#C`. The queue is empty and the start is still undecided. Who wins?

## Traps

- **Racing to the food.** Ask: "Where is the cat when the mouse gets there?" Let them run `race-trap`.
- **Calling a position lost after its first bad move.** Ask: "Has it another move?" Let them run `example-4` for the mouse's moves, and `one-cat-move-saves-it` for the cat's.
- **Leaving out the move of staying put.** Let them run `cat-can-only-stay`, where the cat has no other move.
- **Allowing the move but not counting it.** The count reaches zero one move too early. Let them run `example-4`.
- **Giving the mouse a position that was never settled.** Let them run `nobody-can-move`.
- **Letting a jump go on past a wall.** Let them run `food-behind-wall`.
- **Stopping a jump at the other animal.** Only walls and the edge stop it. Let them run `jump-over-cat`.

## Prerequisites

- Breadth-first search with a queue.
- Moving on a grid by rows and columns.
- Describing a game by its positions.
