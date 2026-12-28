You have balls in `k` colors. There are `balls[i]` balls of color `i`, and the total is even.

All the balls are shuffled, so every order is equally likely. The first half of the balls goes into box one, and the second half goes into box two.

<figure data-figure="question"></figure>

Return the probability that the two boxes hold the same number of distinct colors. Only the number of colors is compared, so the boxes may hold different colors. An answer within `10^-5` of the true value is accepted.

## Constraints

- `k` is `balls.length`
- `1 <= balls.length <= 8`
- `1 <= balls[i] <= 6`
- The sum of `balls` is even
