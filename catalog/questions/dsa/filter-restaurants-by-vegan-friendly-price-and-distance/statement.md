Each restaurant is given as `[id, rating, vegan, price, distance]`. Here `vegan` is `1` when the restaurant is vegan-friendly and `0` when it is not.

A restaurant is kept when it passes all three filters:

- **Vegan:** if `vegan_friendly` is `1`, the restaurant must be vegan-friendly. If it is `0`, any restaurant passes.
- **Price:** its price is at most `max_price`.
- **Distance:** its distance is at most `max_distance`.

Return the ids of the kept restaurants, ordered by rating, highest first. When two restaurants have the same rating, the one with the higher id comes first. If no restaurant is kept, return an empty list.

The picture below shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= restaurants.length <= 10^4`
- `restaurants[i].length == 5`
- `1 <= id, rating, price, distance <= 10^5`
- `vegan` is `0` or `1`, and `vegan_friendly` is `0` or `1`.
- `1 <= max_price, max_distance <= 10^5`
- All ids are different.
