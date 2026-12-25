The string `customers` records who comes to a shop, one character per hour. `Y` at index `i` means a customer comes in hour `i`. `N` means nobody does.

<figure data-figure="question"></figure>

The shop opens at hour 0 and closes at the start of some hour `j`. It is open in every hour before `j` and closed from hour `j` on. Any `j` from `0` to `n` is allowed, where `n` is the length of the string:

- `j = 0` means the shop never opens;
- `j = n` means it stays open for every hour.

The penalty for closing at hour `j` is:

- 1 for each open hour with no customer;
- 1 for each closed hour with a customer.

Return the `j` with the smallest penalty. If several hours tie, return the earliest.

## Constraints

- `1 <= customers.length <= 10^5`
- `customers` contains only `'Y'` and `'N'`
