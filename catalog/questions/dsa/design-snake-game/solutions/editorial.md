## Rebuild the body on every move

The score and the walls are easy. The hard part is the snake's own body, because it moves while we check it. The head goes to a new cell, and in the same move the tail may leave an old one.

Keep the body as a list of cells, head first. Each move then has these steps:

1. Work out the head's new cell. If it is off the board, the game is over.
2. Decide which old cells stay. If the new cell holds the food, all of them do. Otherwise the last one, the tail, drops out.
3. If the new cell is one of those that stay, the snake has hit itself and the game is over.
4. Otherwise the new body is the new cell followed by the cells that stay.

The picture below plays the fourth example. Watch the cells that stay, since they are all the head can hit. When the snake is four cells long, `U` takes the head to the tail's cell and is safe. The next `D` is not.

<figure data-figure="rebuild"></figure>

It is correct, because it follows the rules in order. But every move copies the list and reads through it. For a snake of `L` cells that is O(L) time per move. A snake here has at most 51 cells, so it runs fast enough. On a huge board with a long snake it would not.

## Body as a line with a set of occupied cells

Compare the body before and after a move. The new head is added at the front, and the tail may go from the back. Every cell in between stays exactly where it was, so there is no need to copy it.

So keep one line of cells and touch only its two ends. A line that adds and removes quickly at both ends is called a deque, short for double-ended queue.

One slow part is left: searching the body for the new cell. Keep the same cells in a hash set as well, a collection that answers "is this in here?" in one step. Each move updates both.

The picture below plays the same game. Watch the two ends of the line, and what the set holds when the lookup happens.

<figure data-figure="line-and-set"></figure>

### Why the order matters

The rules compare the head with the body after the tail has moved. So the tail must leave the line and the set before the lookup. At that moment the set holds exactly the cells that stay, and the lookup gives the right answer.

Check first, and the tail's old cell still counts as taken. The test `reverse-into-tail` catches this. A snake of two cells turns back into its own tail, which is allowed, but that code returns -1 and not 1.

Two more slips:

- **Eating any item on the list.** Only the first item not yet eaten is on the board. In the test `later-food-waits`, the snake crosses the second item's cell before eating the first, and nothing should happen.
- **Forgetting that the game is over.** Without a flag, a move after a crash could return a score again. The test `lost-stays-lost` moves once more after hitting a wall.

### Cost

Each move does one lookup and changes at most the two ends, so it takes O(1) time on average, however long the snake is. The line and the set hold `L` cells each, which is O(L) space, besides the food list.

Two languages differ a little. The C++ code uses an ordered set, so its lookup takes O(log L). JavaScript has no built-in deque, and adding to the front of an array shifts the other cells. With at most 51 cells, neither matters here.
