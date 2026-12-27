A shop sells products. `products[i]` is the ID of a product, and `prices[i]` is its price. No two products share an ID.

Customers check out one at a time and are numbered 1, 2, 3 and so on. Every nth customer, meaning customers `n`, `2n`, `3n` and so on, gets `discount` percent off the whole bill. Everyone else pays the full bill.

Implement the class `Cashier`:

- `Cashier(n, discount, products, prices)` sets up the shop.
- `get_bill(product, amount)` serves the next customer and returns what they pay. They buy `amount[j]` units of the product with ID `product[j]`. The full bill is the sum of each amount times that product's price. With the discount, the customer pays `bill * (100 - discount) / 100`.

<figure data-figure="question"></figure>

A bill may list products in any order. An answer within `10^-5` of the true value is accepted.

## Constraints

- `1 <= n <= 10^4`
- `0 <= discount <= 100`
- `1 <= products.length <= 200`, and `prices.length == products.length`
- `1 <= products[i] <= 200` and `1 <= prices[i] <= 1000`
- `1 <= product.length <= products.length`, and `amount.length == product.length`
- Every `product[j]` is in `products`, and no product is listed twice on one bill.
- `1 <= amount[j] <= 1000`
- At most 1000 calls are made to `get_bill`.
