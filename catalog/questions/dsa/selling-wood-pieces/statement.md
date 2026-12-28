You have a rectangular piece of wood, `m` units tall and `n` units wide. A cut goes straight across a whole piece, from side to side or from top to bottom, and leaves two smaller pieces. You can cut those pieces in the same way, as many times as you like.

You are also given `prices`. Each entry `[h, w, price]` says that a piece `h` tall and `w` wide sells for `price`. A shape that isn't listed can't be sold. You can sell any number of pieces of the same shape, and you don't have to sell every piece.

The wood has a grain, so a piece can't be turned. A piece 2 tall and 1 wide is a different shape from a piece 1 tall and 2 wide.

Return the most money the wood can earn.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= m, n <= 200`
- `1 <= prices.length <= 2 * 10^4`
- `prices[i].length == 3`
- `1 <= prices[i][0] <= m` and `1 <= prices[i][1] <= n`
- `1 <= prices[i][2] <= 10^6`
- No two entries in `prices` have the same height and width.
