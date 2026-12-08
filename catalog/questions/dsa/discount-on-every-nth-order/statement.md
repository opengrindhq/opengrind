A shop sells products. Each product has an ID, and `products[i]` is the ID of a product whose price is `prices[i]`. Product IDs are unique.

Customers check out one at a time, and checkouts are numbered from 1 in the order they happen. A checkout is two parallel lists: `product` holds product IDs and `amount` holds quantities, so `amount[j]` units of product `product[j]` are bought. The bill before any discount is the sum of `amount[j]` times the price of `product[j]`.

The shop runs a discount. Every nth customer, meaning customers number n, 2n, 3n and so on, gets `discount` percent off their bill. Everyone else pays the full bill.

Implement the class `Cashier`:

- `Cashier(n, discount, products, prices)` sets up the shop.
- `get_bill(product, amount)` records the next customer and returns what that customer pays. Answers within `10^-5` of the correct value are accepted. The discount is `discount` percent of the bill, so the customer pays `bill * (100 - discount) / 100`.

## Constraints

- `1 <= n <= 10^4`
- `0 <= discount <= 100`
- `1 <= products.length <= 200`, and `prices.length == products.length`
- `1 <= products[i] <= 200`, `1 <= prices[i] <= 1000`, and the elements of `products` are unique
- `1 <= product.length <= products.length`, and `amount.length == product.length`
- every `product[j]` is in `products`, and the elements of `product` are unique
- `1 <= amount[j] <= 1000`
- At most 1000 calls are made to `get_bill`.
