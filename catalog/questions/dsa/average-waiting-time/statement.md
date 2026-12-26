A small restaurant has one cook, who makes one dish at a time. Customers order in turn, and the cook makes their dishes in the order of the list.

You are given `customers`, a list of pairs `[arrival, time]`. A pair holds the minute a customer orders and the minutes their dish takes to cook. The arrivals never go down along the list, and several customers may order in the same minute.

A dish can't start before it is ordered. If the cook is busy, it waits its turn. A customer's wait runs from the minute they order until their dish is ready.

<figure data-figure="question"></figure>

Return the average wait over all customers. It may be a fraction. An answer within `0.00001` of the true value is accepted.

## Constraints

- `1 <= customers.length <= 10^5`
- `1 <= arrival, time <= 10^4` for every customer
- `customers[i][0] <= customers[i + 1][0]` for every valid `i`
