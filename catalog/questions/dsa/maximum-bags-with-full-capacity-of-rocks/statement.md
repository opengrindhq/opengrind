There are `n` bags numbered from `0` to `n - 1`. Bag `i` can hold at most `capacity[i]` rocks, and it currently holds `rocks[i]` rocks. A bag counts as full when it holds exactly its capacity.

You have `additional_rocks` more rocks to place. You may put them in any bags, in any amounts, and you do not have to use all of them.

Return the largest number of bags that can be full at the end.

## Constraints

- `n == capacity.length == rocks.length`
- `1 <= n <= 5 * 10^4`
- `1 <= capacity[i] <= 10^9`
- `0 <= rocks[i] <= capacity[i]`
- `1 <= additional_rocks <= 10^9`
