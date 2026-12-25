A shop sells a row of items. Item `i` costs `prices[i]`.

Each item can earn one discount. Look at the items after item `i`, in order, and find the first one that costs the same as item `i` or less. The price of that item is taken off the price of item `i`. If no later item qualifies, item `i` costs its full price.

Return a list with the final price of every item, in the same order. Every discount uses the original prices.

<figure data-figure="question"></figure>

## Constraints

- `1 <= prices.length <= 500`
- `1 <= prices[i] <= 1000`
