A hero starts in the top-left room of a dungeon. The dungeon is a grid of rooms with `rows` rows and `columns` columns. The hero must reach the bottom-right room. At each step the hero moves one room to the right or one room down.

Each room changes the hero's health by its value. A negative value is a monster that takes health away. A positive value is a potion that adds health. Zero changes nothing. The hero's health must stay at least 1 after every room, including the first room and the last one.

Return the least starting health that lets the hero reach the bottom-right room.

## Constraints

- `1 <= rows, columns <= 200`
- `-1000 <= dungeon[i][j] <= 1000`
