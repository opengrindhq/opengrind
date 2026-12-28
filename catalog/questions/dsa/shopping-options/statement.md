You have four price lists: `pants`, `shirts`, `shoes` and `skirts`. Each list holds the price of every item of that kind.

You buy exactly one item from each list. Count the ways to do this with a total price of at most `budget`.

<figure data-figure="question"></figure>

Two ways are different if they take a different item from any list, even when the prices match.

Return the count. It can be too large for a 32-bit integer.

## Constraints

- `1 <= pants.length, shirts.length, shoes.length, skirts.length <= 300`
- `0 <= each price <= 10^4`
- `1 <= budget <= 10^5`
