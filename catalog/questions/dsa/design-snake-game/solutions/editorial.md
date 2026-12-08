## Rebuild the body on every move

Keep the body as a list of cells, head first. On a move, work out the new head. If the snake eats food, the tail stays. Otherwise the tail drops off. Then check whether the new head is on the rest of the body, or off the board. This is correct. Each move costs time proportional to the snake's length, and the board is at most 10 by 10, so the length stays small.

## Body as a line with a set of occupied cells

Keep the body as a line of cells, head first, plus a set of the occupied cells. A move does three things in order. Work out the new head and reject it if it is off the board. If there is no food on the new cell, remove the tail from the line and from the set. Then reject the new head if its cell is still in the set. Otherwise add it at the front of the line and to the set.

Removing the tail first is what lets the head enter the cell the tail has just left. If the head moved first, that cell would still count as body.

Take the first example. The snake starts at (0, 0). R moves it to (0, 1), which is not food, so the tail (0, 0) is removed and the score stays 0. The next R reaches (0, 2), which is the food, so the tail stays and the score is 1.

The first approach costs O(L) per move and the second O(1) per move, where L is the snake's length. Both use O(L) space.
