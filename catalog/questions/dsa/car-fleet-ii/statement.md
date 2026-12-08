A single-lane road carries several cars, all heading toward the same end, and each keeps its own constant speed. You get `cars`, where `cars[i] = [position, speed]`: car `i` starts `position` metres from the start of the road and drives at `speed` metres per second. Positions are in increasing order, so each car starts ahead of the one before it.

Treat each car as a point. Two cars collide when they reach the same position. After a collision, the cars join into one fleet that keeps moving together at the speed of the slowest car in it. A fleet can collide with other cars in the same way.

For each car, return the time in seconds at which it first collides with the car or fleet directly ahead of it. Return `-1` if it never collides with one.

Answers within `10^-5` of the true value are accepted.

## Constraints

- `1 <= cars.length <= 10^5`
- `cars[i].length == 2`
- `1 <= position, speed <= 10^6`
- `cars[i][0] < cars[i + 1][0]`
