There are `n` houses in a row, numbered from 0 to n - 1. Each buyer makes one offer, written as `[start, end, gold]`. They want every house from `start` to `end`, both included, and pay `gold` for all of them together.

You choose which offers to accept. An accepted offer gets all of its houses, and no house can go to two buyers. Houses can stay unsold.

<figure data-figure="question"></figure>

Return the most gold you can earn. The offers come in any order, and two buyers can make the same offer.

## Constraints

- `1 <= n <= 10^5`
- `1 <= offers.length <= 10^5`
- `offers[i].length == 3`
- `0 <= start <= end <= n - 1`
- `1 <= gold <= 10^3`
