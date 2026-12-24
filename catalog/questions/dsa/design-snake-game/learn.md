## Pattern

Simulate a moving object by changing only what moves: a line of cells that gains one at the front and loses one at the back, with a set of the same cells for quick checks.

## Key insight

A move changes only the two ends of the snake. The new head is compared with the cells that stay, so unless the snake eats, the tail must leave before the check.

## Questions that lead there

1. Show `question`. Where is the snake, and which food item can it eat now?
2. How would you store the snake so that you know where its head and its tail are?
3. A move takes the head to an empty cell. Which cells does the snake cover now, and which one has it left?
4. What is different when the new cell holds the food?
5. Show `rebuild`, then step through it. Before each step, ask which cells will stay.
6. Stop before the `U` move. The head is going to the cell the tail is in. Is that a crash? Why not?
7. Stop before the next `D`. Why is that one a crash?
8. Each move copied the whole list. Which cells really changed?
9. How could you tell whether a cell is taken without reading the whole body?
10. Now show `line-and-set`, then step through it. At the `U` move, what would the lookup say if the tail were still in the set?
11. What should a call return after the game is over, and how does the code remember that?

## Traps

- **Checking before the tail leaves.** Ask which cells the snake covers after the move. Let them run `reverse-into-tail`.
- **Removing the tail from the line but not from the set.** The set then fills up with cells the snake has left. Let them run `tail-leaves-cell`.
- **Checking only the walls.** Let them run `self-collision`.
- **Letting the snake eat any item on the list.** Only one item is on the board at a time. Let them run `later-food-waits`.
- **Playing on after a crash.** Let them run `lost-stays-lost`.
- **Swapping width and height.** Rows go up to the height and columns up to the width. Let them run `example-1`, on a board that isn't square.

## Prerequisites

- Cells of a grid as row and column pairs.
- Lists: adding at the front, removing at the back.
- Sets: asking whether something is in one.
