A shop sells `n` kinds of item, numbered `0` to `n - 1`. One piece of item `i` costs `price[i]`. The shop also sells bundles, called offers. The first `n` numbers of `special[k]` say how many pieces of each item offer `k` holds. The last number, `special[k][n]`, is the price of the whole offer.

A customer needs exactly `needs[i]` pieces of each item `i`. They can buy any offer as many times as they like, but always whole, and buy any other pieces one at a time. They may never take more pieces of an item than they need, even if that would cost less. An offer may cost more than its pieces do one at a time.

Return the least total the customer can pay.

<figure data-figure="question"></figure>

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
