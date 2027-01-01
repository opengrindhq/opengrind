You get a list of positive integers `nums`. Values may repeat.

Cut the list into exactly three pieces. Each piece is a run of neighbouring elements and holds at least one. The pieces keep the list's order, and every element belongs to one piece.

A piece costs the value of its first element, whatever else it holds. The total cost is the sum of the three pieces' costs.

Return the lowest total cost you can get.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
