A garden has some trees. Put the tightest fence around all of them: the boundary of the smallest shape with no dents that holds every tree. No dents means that a straight line between any two of its points stays inside the shape.

Each tree is given as `trees[i] = [x, y]`, two integers for its position. Return the positions of all the trees that stand on the fence, in any order.

A tree on a straight stretch of the fence, between two other trees, is on the fence. A tree inside the shape is not. If all the trees are on one straight line, the fence is that line, so every tree is on it. A single tree is on its own fence.

<figure data-figure="question"></figure>

## Constraints

- `1 <= trees.length <= 3000`
- `trees[i].length == 2`
- `0 <= x, y <= 100`
- No two trees share a position.
