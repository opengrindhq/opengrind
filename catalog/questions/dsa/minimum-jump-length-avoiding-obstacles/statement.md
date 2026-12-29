You stand at position 0 on a straight line. The list `obstacles` gives the positions that hold an obstacle.

Pick one jump length, a positive whole number, and jump forward again and again. Every jump has that same length. With a length of 3 you land on 3, 6, 9 and so on.

You may jump over an obstacle, but you may never land on one. You are done once you land past the largest obstacle.

<figure data-figure="question"></figure>

Return the smallest jump length that gets you past every obstacle without landing on one.

## Constraints

- `1 <= obstacles.length <= 10^5`
- `1 <= obstacles[i] <= 10^4`
- Obstacles may repeat and may come in any order.
