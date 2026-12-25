A walker starts on the origin, `(0, 0)`, of a grid with no edges. The string `path` holds the walker's steps, read from left to right. Each letter moves the walker one square:

- `N` is north, one up.
- `S` is south, one down.
- `E` is east, one right.
- `W` is west, one left.

<figure data-figure="question"></figure>

Return `true` if the walker ever stands on the same square twice. The origin counts as the first square. Return `false` if every square along the way is new.

## Constraints

- `1 <= path.length <= 10^4`
- `path[i]` is `'N'`, `'S'`, `'E'` or `'W'`
