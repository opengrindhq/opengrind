Cars stand in a line on an endless road, each at its own point. They are numbered `0` to `n - 1` from left to right. `directions[i]` says what car `i` does: `L` means it moves left, `R` means it moves right, and `S` means it stands still. All moving cars have the same speed.

<figure data-figure="question"></figure>

When two cars moving toward each other crash, that adds 2 to the number of collisions. When a moving car runs into a stopped car, that adds 1.

Cars that crash stop where they met and never move again. Until it crashes, a car keeps its direction.

Return the total number of collisions.

## Constraints

- `1 <= directions.length <= 10^5`
- `directions[i]` is `L`, `R` or `S`.
