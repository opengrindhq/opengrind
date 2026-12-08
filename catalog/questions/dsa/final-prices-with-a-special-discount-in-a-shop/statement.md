A shop has a row of items, and the array `prices` holds the cost of each one, so item `i` costs `prices[i]`.

Buying item `i` earns a reduction equal to the cost of the earliest later item, at some position `j > i`, that costs no more than item `i` does. If no later item costs that little, item `i` earns no reduction.

Return an array `answer`, where `answer[i]` is what you pay for item `i` once its reduction, if any, is taken off.

## Constraints

- `1 <= prices.length <= 500`
- `1 <= prices[i] <= 1000`
