You keep a fixed stock count for each item. `items` lists the item names, all different, and `counts[i]` is how many units of `items[i]` are in stock at the start.

Requests arrive in order. Each request asks for one unit of one item. It can be fulfilled only if at least one unit of that item is still in stock at that moment, and fulfilling it uses up one unit. A request for an item that is not in `items` can never be fulfilled.

Return a list of booleans where the i-th value is true if the i-th request can be fulfilled and false if it cannot.

## Constraints

- `1 <= items.length <= 10^5`
- `counts.length` equals `items.length`
- Item names are all different.
- `0 <= counts[i] <= 10^9`
- `1 <= requests.length <= 10^5`
- Each item name has 1 to 10 characters.
