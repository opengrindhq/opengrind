There are `colonies` colonies, numbered from 0. Each colony has `houses` houses, also numbered from 0.

You can make three kinds of move, and each takes 1 second:

- **Teleport:** go from any house to any other house in the same colony.
- **Boundary step:** go from the last house of colony `c` to the first house of colony `c + 1`, or back the other way.
- **Secret path:** each row of `paths` is `[from_colony, from_house, to_colony, to_house]`. It takes you from the first house named to the second. It works in that direction only. The same row may appear more than once.

<figure data-figure="question"></figure>

You start at house `source_house` of colony `source_colony`. Return the fewest seconds needed to get to house `target_house` of colony `target_colony`. The two may be the same house. The target can always be reached.

## Constraints

- `1 <= colonies <= 1000`
- `1 <= houses <= 100`
- `0 <= len(paths) <= 100000`
- For every path row, `0 <= from_colony, to_colony < colonies` and `0 <= from_house, to_house < houses`
- `0 <= source_colony, target_colony < colonies` and `0 <= source_house, target_house < houses`
