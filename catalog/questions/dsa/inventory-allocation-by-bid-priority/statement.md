You have `stock` identical units of one product. Customer `i` bids `bids[i]` and asks for `requests[i]` units.

Serve the highest bid first. A lower bid only gets units left after every higher bid has been served.

Customers with the same bid share in rounds. In each round, go through them in index order and give one unit to each customer who still wants one. Stop when they all have what they asked for, or when the stock runs out.

<figure data-figure="question"></figure>

Return the indices of the customers who got fewer units than they asked for, in increasing order. Return an empty list if there are none. A customer who asked for 0 units is always fully served.

## Constraints

- `1 <= bids.length == requests.length <= 10^5`
- `0 <= bids[i] <= 10^9`
- `0 <= requests[i] <= 10^4`
- `0 <= stock <= 10^9`
