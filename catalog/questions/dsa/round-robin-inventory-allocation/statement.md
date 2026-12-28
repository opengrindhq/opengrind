A shop has `inventory` identical units in stock. Customer `customer_ids[i]` wants `quantities[i]` units, bids `bids[i]`, and asked at time `times[i]`.

The customers stand in one line, highest bid first. If two bids are equal, the earlier time goes first.

Hand out the units in rounds. In each round, go down the line and give one unit to every customer who has fewer units than they want. Stop as soon as the stock runs out, even partway through a round. Stop too when nobody wants more.

<figure data-figure="question"></figure>

Return the ids of the customers who received no units, in ascending order. A customer who wants 0 units receives none, so they are on the list. If everyone received a unit, return an empty list.

## Constraints

- `1 <= customer_ids.length <= 10^5`, and the four lists have the same length
- `customer_ids` holds distinct integers from 1 to 10^9
- `0 <= quantities[i] <= 10^9`
- `0 <= bids[i] <= 10^9`, and bids may repeat
- `times` holds distinct integers from 0 to 10^9
- `0 <= inventory <= 10^9`
