There are `n` tiles in a ring, numbered from `0` to `n - 1`. Tile `n - 1` is next to tile `0`. `colors[i]` is the colour of tile `i`, either `0` or `1`.

A group of `size` tiles is a starting tile and the `size - 1` tiles after it, going round the ring. The group is alternating when every two neighbours inside it have different colours.

You are given a list of queries, to handle in order. Each is one of two kinds:

- `[1, size]`: count the alternating groups of `size` tiles. Each starting tile gives its own group, so count starting tiles.
- `[2, index, color]`: set the colour of tile `index` to `color`. It may already have that colour. The change stays for all later queries.

<figure data-figure="question"></figure>

Return the answers to the queries of the first kind, in order.

## Constraints

- `4 <= colors.length <= 5 * 10^4`
- `colors[i]` is `0` or `1`
- `1 <= queries.length <= 5 * 10^4`
- For a query `[1, size]`: `3 <= size <= colors.length - 1`
- For a query `[2, index, color]`: `0 <= index <= colors.length - 1` and `color` is `0` or `1`
