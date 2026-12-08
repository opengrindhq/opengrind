Each restaurant is given as `[id, rating, vegan, price, distance]`. Here `vegan` is `1` when the restaurant is vegan-friendly and `0` when it is not.

Three filters are applied:

- `vegan_friendly` is `1` when only vegan-friendly restaurants are wanted, and `0` when any restaurant is fine.
- `max_price` is the highest price allowed.
- `max_distance` is the furthest distance allowed.

A restaurant is kept when it passes every filter: its price is at most `max_price`, its distance is at most `max_distance`, and, if `vegan_friendly` is `1`, it is vegan-friendly.

Return the ids of the kept restaurants, ordered by rating, highest first. If no restaurant is kept, return an empty list. When two restaurants have the same rating, the one with the higher id comes first.

## Constraints

- `1 <= restaurants.length <= 10^4`
- `restaurants[i].length == 5`
- `1 <= id, rating, price, distance <= 10^5`
- `vegan` is `0` or `1`, and `vegan_friendly` is `0` or `1`.
- `1 <= max_price, max_distance <= 10^5`
- All ids are different.
