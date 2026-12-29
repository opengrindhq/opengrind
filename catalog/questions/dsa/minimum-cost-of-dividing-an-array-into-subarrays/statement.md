You get two lists of the same length, `nums` and `cost`, and an integer `k`. Cut the lists at the same places into consecutive, non-empty pieces, and number the pieces 1, 2, 3 and so on from left to right.

The price of a piece is one sum multiplied by another:

- **The rate:** the sum of `nums` from the very start of the list to the end of this piece, plus `k` times the piece's number.
- **The cost:** the sum of `cost` over this piece only.

Return the lowest total price over all ways to cut. You may use one piece or as many as there are numbers.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `cost.length == nums.length`
- `1 <= nums[i], cost[i] <= 1000`
- `1 <= k <= 1000`
