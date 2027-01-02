A hallway floor is a row of tiles, numbered from 0. The string `floor` gives each tile's colour: `floor[i]` is `1` if tile `i` is white and `0` if it is black.

You have `num_carpets` black carpets. Each one covers exactly `carpet_len` tiles in a row and must lie fully on the floor. Carpets may overlap.

<figure data-figure="question"></figure>

A white tile stays visible if no carpet covers it. Place the carpets so that as few white tiles as possible stay visible, and return that number.

## Constraints

- `1 <= carpet_len <= floor.length <= 1000`
- `floor[i]` is `0` or `1`
- `1 <= num_carpets <= 1000`
