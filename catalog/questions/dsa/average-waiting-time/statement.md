A small restaurant has one cook. Customers come in at known times, and each one orders a dish that takes the cook a known time to make. The cook makes one dish at a time and takes the orders in the order they were placed.

A customer's dish cannot start before the customer orders it. If the cook is busy when an order comes in, the dish waits its turn. The customer's wait runs from the moment they order until the dish is ready.

Each customer is described by a pair `[arrival, time]`: the minute they order, and the minutes the cook needs for their dish. The arrivals are given in non-decreasing order, and customers who order in the same minute are served in the order they appear in the list.

Return the average wait over all customers. Answers within 10^-5 of the true value are accepted.

## Constraints

- `1 <= customers.length <= 10^5`
- `1 <= arrival, time <= 10^4` for every customer
- `customers[i][0] <= customers[i + 1][0]` for every valid `i`
