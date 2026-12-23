Balloons hang in a row. Balloon `i` is painted with the number `nums[i]`. You burst all of them, one at a time, in any order you choose.

Bursting a balloon pays `left × burst × right` coins. Here `burst` is its own number. `left` and `right` are the numbers on the balloons beside it at that moment. If no balloon is left on one side, that side counts as 1.

After a burst the row closes up, so the balloons on its two sides become neighbours.

Return the most coins you can collect.

<figure data-figure="question"></figure>

A balloon can be painted 0, and numbers can repeat.

## Constraints

- `n == nums.length`
- `1 <= n <= 300`
- `0 <= nums[i] <= 100`
