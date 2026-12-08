There are `n` tiles standing in a ring and numbered from `0` to `n - 1`. Tile `n - 1` is next to tile `0`. Each tile is coloured `0` or `1`.

A group of `size` tiles starts at some tile and takes the next `size` tiles going round the ring. The group is alternating when every two neighbours inside it have different colours.

You are given a list of queries. Each query is one of two kinds:

- `[1, size]`: count the alternating groups of `size` tiles. Each starting tile gives its own group, so count starting tiles.
- `[2, index, color]`: set the colour of tile `index` to `color`.

Return the answers to the queries of the first kind, in the order they appear.

## Constraints

- `4 <= colors.length <= 5 * 10^4`
- `colors[i]` is `0` or `1`
- `1 <= queries.length <= 5 * 10^4`
- For a query `[1, size]`: `3 <= size <= colors.length - 1`
- For a query `[2, index, color]`: `0 <= index <= colors.length - 1` and `color` is `0` or `1`
