## Play the game out

The rules allow many different games, even from one start. We want only the longest and the shortest, so take them one at a time.

### The most moves

A lifted stone always lands between the two outer stones. So every move brings the outer stones closer, by at least one spot. Any spot left outside them is lost, because no stone can land there again.

To make the game last, lose as little as possible with each move. Lift an outer stone and put it down one spot further in. When one side is stuck against the middle stone, use the other side.

In the picture below, count the crossed-out spots. Each move adds exactly one.

<figure data-figure="long-game"></figure>

No game can be longer. The start has 3 free spots between 2 and 7, every move uses up at least one, and these moves use up only one each.

### The fewest moves

If the stones are already in a row, the answer is 0. Otherwise, try every first move: each outer stone, on each free spot. The stones are in a row when the outer two are 2 apart.

<figure data-figure="first-moves"></figure>

One of the six works, so the fewest is 1. If none had worked, the answer would be 2. We will see why two moves are always enough.

### Cost

Say the outer stones are `d` apart. The long game takes about `d` moves, and there are about `2d` first moves to try. That is O(d) time. The Python code keeps the first moves in a list, which takes O(d) space. The other languages try them one by one, in O(1) space.

That is fast enough here. But both answers can be read off the start, without playing at all.

## Sort the stones and count the gaps

**One move leaves two neighbouring stones where they are, so only the distance between those two decides whether it can end the game.** Call the sorted positions `x`, `y` and `z`.

### One move, or two

If `z - x` is 2, the stones are already in a row and the fewest is 0. Otherwise at least one move is needed.

The two stones that stay are either `x` and `y`, or `y` and `z`. The picture below shows how close they can be. It draws `x` and `y`; the other pair works the same way.

<figure data-figure="close-pair"></figure>

So one move is enough when either pair is 1 or 2 apart. When both pairs are 3 or more apart, one move can't do it. Two moves always can:

<figure data-figure="two-hops"></figure>

### The most, without playing

The longest game uses up one free spot with each move. So **the most moves is the number of free spots at the start**. From `x` to `z` there are `z - x + 1` spots, and three of them hold stones. That leaves `z - x - 2`. For 2, 4 and 7 it is 7 − 2 − 2 = 3, the three moves we played.

### The near miss

It is easy to say that one move is enough only when two stones touch. The test `edge-one-gap-two` has stones at 1, 3 and 5. No two touch, yet moving 1 to 4 ends the game. Going one too far is wrong as well. In `edge-diff-three-low` the stones are at 1, 4 and 10. The first two are 3 apart, and one stone can't fill both spots between them.

### Cost

Sorting three numbers and comparing them takes the same time for any input. That is O(1) time and O(1) space.
