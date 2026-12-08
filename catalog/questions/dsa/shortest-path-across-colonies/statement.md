There are `colonies` colonies, numbered from 0. Each colony has `houses` houses, numbered from 0. A house is named by its colony and its number inside that colony.

Every move takes 1 second. A move is one of these:

- Teleport: go from any house to any other house in the same colony.
- Boundary step: go from the last house of colony `c` to the first house of colony `c + 1`, or from the first house of colony `c + 1` back to the last house of colony `c`.
- Secret path: each row of `paths` is `[from_colony, from_house, to_colony, to_house]`. It lets you go from the house named by the first two numbers to the house named by the last two, in a single move. It works in that direction only.

Return the fewest seconds needed to get from the source house to the target house. The source and the target may be the same house, and the target can always be reached.

## Constraints

- `1 <= colonies <= 1000`
- `1 <= houses <= 100`
- `0 <= len(paths) <= 100000`
- For every path row, `0 <= from_colony, to_colony < colonies` and `0 <= from_house, to_house < houses`
- `0 <= source_colony, target_colony < colonies` and `0 <= source_house, target_house < houses`
