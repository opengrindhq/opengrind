A walker starts at the origin of a flat grid. The walk is a string of steps. Each character is one unit move: `N` for north, `S` for south, `E` for east and `W` for west.

Return `true` if the walk ever stands on a square it has already stood on, including the origin. Return `false` if every square along the way is new.

## Constraints

- `1 <= path.length <= 10^4`
- `path[i]` is `'N'`, `'S'`, `'E'` or `'W'`
