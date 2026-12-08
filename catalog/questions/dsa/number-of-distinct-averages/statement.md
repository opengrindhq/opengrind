You get a list of whole numbers. Its length is even.

Keep going until the list is empty. In each round, take out the smallest value and the largest value that remain, and record the average of those two. If several values tie for the smallest or the largest, any one of them can be taken out.

Return how many different averages were recorded.

## Constraints

- `2 <= nums.length <= 100`
- `nums.length` is even.
- `0 <= nums[i] <= 100`
