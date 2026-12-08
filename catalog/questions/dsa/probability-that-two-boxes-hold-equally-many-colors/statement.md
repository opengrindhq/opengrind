There are some balls in `k` colors, and color `i` has `balls[i]` of them. Balls of one color look alike.

Put all the balls into a random order, where every order is equally likely. Then the first half of the balls goes into box one, and the second half goes into box two. The two boxes are different from each other.

Find the chance that both boxes hold the same count of distinct colors. An answer within 10^-5 of the true value is accepted.

## Constraints

- `1 <= balls.length <= 8`
- `1 <= balls[i] <= 6`
- `sum(balls)` is even
