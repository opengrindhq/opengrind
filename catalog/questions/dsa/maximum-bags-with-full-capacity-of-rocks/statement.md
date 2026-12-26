There are `n` bags, numbered from `0` to `n - 1`. Bag `i` holds `rocks[i]` rocks now, and it is **full** when it holds exactly `capacity[i]` rocks. A bag can't hold more than its capacity.

You also have `additional_rocks` spare rocks. Put them into any bags you like. You don't have to use them all, but you can't take out rocks that are already in a bag.

<figure data-figure="question"></figure>

Return the largest number of bags that can be full at the end. A bag that is full from the start counts.

## Constraints

- `n == capacity.length == rocks.length`
- `1 <= n <= 5 * 10^4`
- `1 <= capacity[i] <= 10^9`
- `0 <= rocks[i] <= capacity[i]`
- `1 <= additional_rocks <= 10^9`
