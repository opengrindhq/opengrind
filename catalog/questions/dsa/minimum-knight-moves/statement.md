A knight stands on square `(0, 0)` of a chessboard that goes on forever in every direction. In one move, it jumps two squares along one axis and one square along the other, each in either direction. So from any square it can jump to eight others.

Given a target square `(x, y)`, return the fewest moves the knight needs to reach it. If the target is `(0, 0)`, return `0`. Every square can be reached.

<figure data-figure="question"></figure>

## Constraints

- `x` and `y` are integers from `-300` to `300`
- `|x| + |y| <= 300`
