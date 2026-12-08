Cars stand on an endless road, one car per point. Cars are labeled `0` through `n - 1` in order, starting from the left. `directions[i]` is `L` if car `i` moves left, `R` if it moves right, and `S` if it stays where it is. All moving cars have the same speed.

When two cars moving in opposite directions crash, the count of collisions goes up by 2. When a moving car crashes into a stopped car, the count goes up by 1. After a crash, the cars involved stop where they met and can't move again. Other than that, a car keeps its direction.

Return the total number of collisions that happen on the road.

## Constraints

- `1 <= directions.length <= 10^5`
- `directions[i]` is `L`, `R` or `S`.
