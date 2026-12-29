You get a list of positive integers, `nums`. Its length is a power of 2, and values may repeat.

Play in rounds until one number is left. Each round cuts the current list into neighbouring pairs: the first two numbers, then the next two, and so on. Number the pairs from 0, starting again in each round.

- An even-numbered pair keeps its smaller number.
- An odd-numbered pair keeps its larger number.

The kept numbers, in the same order, are the list for the next round.

<figure data-figure="question"></figure>

Return the last number left. If `nums` starts with one number, return that number.

## Constraints

- `1 <= nums.length <= 1024`
- `nums.length` is a power of 2
- `1 <= nums[i] <= 10^9`
