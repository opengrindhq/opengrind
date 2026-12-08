A shop sells `n` kinds of item, numbered `0` to `n - 1`. Item `i` costs `price[i]` when bought on its own. The shop also sells bundles, called offers. Offer `k` is `special[k]`: its first `n` entries say how many pieces of each item the bundle holds, and its last entry, `special[k][n]`, is the price of the whole bundle. A bundle is always bought whole.

A customer needs `needs[i]` pieces of item `i`. Find the least total the customer must pay to end up with exactly those pieces. Any offer can be bought as many times as the customer likes, and offers can be mixed with single purchases. The customer never takes more pieces of an item than needed, even when an extra piece would lower the total. Pieces that no offer covers are bought one at a time at their price.

Return that least total.

## Constraints

- `n == price.length == needs.length`
- `1 <= n <= 6`
- `0 <= price[i] <= 10`
- `0 <= needs[i] <= 10`
- `1 <= special.length <= 100`
- `special[k].length == n + 1`
- `0 <= special[k][j] <= 50`
- `0 <= special[k][n] <= 50`
- Every offer holds at least one piece of some item.
