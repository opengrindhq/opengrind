There are `n` houses in a row, numbered from 0 to n - 1. A buyer makes an offer written as `[start, end, gold]`: they want every house from `start` to `end`, both included, and they will pay `gold` for all of them together.

You can accept any set of offers, but no house can go to two buyers. You may turn down any offer, and some houses can stay unsold.

Return the most gold you can earn.

## Constraints

- `1 <= n <= 10^5`
- `1 <= offers.length <= 10^5`
- `offers[i].length == 3`
- `0 <= start <= end <= n - 1`
- `1 <= gold <= 10^3`
