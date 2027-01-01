`n` friends stand in a circle, numbered 1 to `n` in order. After friend `n` comes friend 1 again.

<figure data-figure="question"></figure>

Friend 1 starts with the ball. In round 1, friend 1 throws it `k` places forward. In round 2, whoever caught it throws it `2 * k` places forward. In round `r`, the throw is `r * k` places, always in the same direction. One place forward is the next friend.

The game ends as soon as a friend catches the ball for the second time. Friend 1 holding it at the start counts as the first catch. Friends the ball only flies past don't catch it.

Return the numbers of the friends who never caught the ball, smallest first. If everyone caught it, return an empty list.

## Constraints

- `1 <= k <= n <= 50`
