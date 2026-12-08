Picture `n` friends standing in a loop. They are labelled 1 to `n` as you walk round the loop in one direction, with friend `n` beside friend 1.

Friend 1 starts with the ball. In round `r` (rounds are counted from 1), whoever holds the ball throws it forward `r * k` places along the loop. One place is the next friend, two places skips one friend, and the count wraps back to friend 1 after friend `n`.

The game stops as soon as some friend catches the ball a second time. Friend 1 already counts as having caught it at the start.

Return the labels of the friends who never caught the ball, smallest first. The answer can be an empty list.

## Constraints

- `1 <= k <= n <= 50`
