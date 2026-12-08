A rectangular piece of wood is `m` units tall and `n` units wide. You can cut it straight across its whole height, or straight across its whole width, which splits it into two smaller pieces. Each piece you get can be cut the same way, and you can make as many cuts as you like.

You are given `prices`, where `[h, w, price]` means a piece `h` tall and `w` wide sells for `price`. You may sell as many pieces of one shape as you can cut, and you don't have to sell every piece. The wood has a grain, so a piece cannot be turned: a piece `h` tall and `w` wide is a different shape from one `w` tall and `h` wide.

Return the most money the wood can earn.

## Constraints

- `1 <= m, n <= 200`
- `1 <= prices.length <= 2 * 10^4`
- `prices[i].length == 3`
- `1 <= prices[i][0] <= m` and `1 <= prices[i][1] <= n`
- `1 <= prices[i][2] <= 10^6`
- No two entries in `prices` have the same height and width.
