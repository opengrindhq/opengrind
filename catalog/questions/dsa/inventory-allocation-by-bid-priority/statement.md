You have `stock` identical units of one product. Customer `i` has a bid `bids[i]` and asks for `requests[i]` units.

Units are handed out in order of bid, highest bid first. Customers who bid the same amount share their group's units in rounds: in each round, every customer in that group who still wants a unit gets one, in index order, until the units run out or everyone in the group is satisfied. A group only gets the units left after all higher bids have been served. Any customer reached after the stock is gone gets nothing.

Return the indices of customers who did not receive their full request, in increasing order. A customer who asked for 0 units is always fully served.

## Constraints

- `1 <= bids.length == requests.length <= 10^5`
- `0 <= bids[i] <= 10^9`
- `0 <= requests[i] <= 10^4`
- `0 <= stock <= 10^9`
