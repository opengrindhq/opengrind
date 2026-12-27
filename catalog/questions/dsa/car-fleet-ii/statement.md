Several cars drive the same way along one long lane, and no car can pass another. You get `cars`, where `cars[i] = [position, speed]`. Car `i` starts `position` metres along the road and drives at `speed` metres per second. The cars are listed from back to front, so positions increase and no two are equal.

<figure data-figure="question"></figure>

Treat each car as a point. Two cars collide when they reach the same position. From then on they drive together as one fleet, at the speed of the slower one. A fleet can run into the next car or fleet in the same way, and it always moves at the speed of its slowest car.

For each car, return the time in seconds when it first collides with the car or fleet ahead of it. Being hit from behind doesn't count. Return `-1` for a car that never runs into anything ahead.

Return one number for each car, in the order given. Answers within `10^-5` of the true value are accepted.

## Constraints

- `1 <= cars.length <= 10^5`
- `cars[i].length == 2`
- `1 <= position, speed <= 10^6`
- `cars[i][0] < cars[i + 1][0]`
