You get a list of whole numbers. Its length is even, and values can repeat.

Play rounds until the list is empty. In each round, take out the smallest value and the largest value that remain, and record the average of the two. If several values tie for the smallest or the largest, take out any one of them.

<figure data-figure="question"></figure>

An average can be a fraction, such as 1.5. Return how many different averages were recorded.

## Constraints

- `2 <= nums.length <= 100`
- `nums.length` is even.
- `0 <= nums[i] <= 100`
