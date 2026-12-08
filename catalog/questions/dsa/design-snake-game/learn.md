## Pattern

Simulating a moving object on a grid, where the state is a list of positions that changes one step at a time.

## Key insight

Each move adds one cell at the head and, unless the snake grows, removes one cell at the tail. Checking the head against the body is only correct after the tail has left, so the order of those steps matters.

## Questions that lead there

1. What does a move change in the snake's body, and what stays the same?
2. Before a move lands, which cells are occupied? After it lands?
3. If the head enters the cell the tail is leaving, is that a crash?
4. How do you check quickly whether a cell is occupied, without scanning the whole body?
5. Once the game is over, what should later moves return?

## Traps

- **Entering the tail's old cell.** On a move without food, the tail leaves in the same move. Let them run `reverse-into-tail`.
- **Forgetting the body.** Walls are not the only way to crash. Let them run `self-collision`.
- **Food arrives one item at a time.** The next item only appears after the current one is eaten. Let them check the order with `food-in-order`.

## Prerequisites

- Positions on a grid as row and column pairs.
- Sets: check membership in one step.
