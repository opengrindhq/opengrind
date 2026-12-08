You have a stock of identical items. Several customers each want some of them. Customer `customer_ids[i]` asks for `quantities[i]` units, bids `bids[i]`, and sent the request at time `times[i]`.

Hand out the stock in rounds. Customers are served in order of highest bid first. If two bids are equal, the earlier time goes first. In each round, go through the customers in that order, and give one unit to each customer who has not yet received their full quantity. Stop as soon as the stock runs out, even partway through a round.

Return the ids of the customers who received no units, sorted in ascending order. A customer who asked for nothing receives nothing, so is included.

## Constraints

- `1 <= customer_ids.length <= 10^5`, and the four lists have the same length
- `customer_ids` holds distinct integers from 1 to 10^9
- `0 <= quantities[i] <= 10^9`
- `0 <= bids[i] <= 10^9`
- `times` holds distinct integers from 0 to 10^9
- `0 <= inventory <= 10^9`
