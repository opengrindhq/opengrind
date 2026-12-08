A country has `n` cities, numbered from `0` to `n - 1`. Every pair of cities is joined by a path of two-way roads, and there are no loops, so the roads form a tree with `n - 1` roads. The capital is city `0`. Each entry `roads[i] = [a, b]` is a two-way road between cities `a` and `b`.

Each city has one representative and one car. A representative must reach the capital for a meeting.

A representative can drive the car in their own city toward the capital. They can also switch to another car they meet on the way and ride with the people in it. A car carries at most `seats` people at a time, and every road that a car drives along costs one litre of fuel. Cars may drive on any road, and a car can wait where it is.

Return the least number of litres of fuel needed to bring every representative to the capital. If all representatives are already in the capital, the answer is `0`.

## Constraints

- `1 <= n <= 10^5`, where `n` is the number of roads plus one
- `roads.length == n - 1`
- `roads[i].length == 2`
- `0 <= roads[i][0], roads[i][1] < n`
- `roads[i][0] != roads[i][1]`
- The roads form a tree.
- `1 <= seats <= 10^5`
