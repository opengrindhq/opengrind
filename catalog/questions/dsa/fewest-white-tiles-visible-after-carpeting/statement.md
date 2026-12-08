A hallway floor is a row of tiles, numbered from 0. Each tile is white (`1`) or black (`0`). The string `floor` gives the colour of every tile, so `floor[i]` describes tile `i`.

You have `num_carpets` black carpets. Each carpet covers exactly `carpet_len` tiles in a row and must lie fully on the floor. Carpets may overlap, and each one can go anywhere on the floor. A white tile stays visible if no carpet covers it.

Place every carpet so that as few white tiles as possible stay visible. Return that smallest number.

## Constraints

- `1 <= carpet_len <= floor.length <= 1000`
- `floor[i]` is `0` or `1`
- `1 <= num_carpets <= 1000`
