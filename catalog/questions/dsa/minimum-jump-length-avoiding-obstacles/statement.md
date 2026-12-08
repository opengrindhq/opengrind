You start at position 0 on a straight line. Some positions hold obstacles, given as `obstacles`. Every jump you make has the same length, `jump`, a positive whole number, so your landing spots are `jump`, then `jump` plus `jump`, then three times `jump`, and so on. You may never land on an obstacle. The last jump may overshoot, so once a landing spot is past the largest obstacle you have got past them all.

Return the smallest jump length that gets you past every obstacle without landing on one.

## Constraints

- `1 <= obstacles.length <= 10^5`
- `1 <= obstacles[i] <= 10^4`
- Obstacles may repeat and may come in any order.
