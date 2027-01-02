A shop keeps a count of each item in stock. `items` lists the item names, and `counts[i]` is how many units of `items[i]` there are at the start.

Requests arrive in the order of `requests`. Each one asks for one unit of one item. It is fulfilled if at least one unit of that item is left at that moment, and that uses the unit up. Otherwise it fails and changes nothing. An item that is not in `items` has no units.

<figure data-figure="question"></figure>

Return a list of booleans, one for each request in order: `true` if it is fulfilled, `false` if not.

## Constraints

- `1 <= items.length <= 10^5`
- `counts.length` equals `items.length`
- Item names are all different. The same name can be requested many times.
- `0 <= counts[i] <= 10^9`
- `1 <= requests.length <= 10^5`
- Each name, in `items` or `requests`, has 1 to 10 characters.
