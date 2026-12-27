You are given a list of whole numbers, `nums`. The same value may appear more than once.

An arrangement puts all the numbers in a row, in any order. It is squareful when every two neighbours add up to a perfect square. A perfect square is a whole number multiplied by itself, such as 0, 1, 4, 9 or 16.

<figure data-figure="question"></figure>

Return how many different squareful arrangements there are. Two arrangements are different when some position holds a different value. So swapping two equal numbers doesn't make a new one.

A single number has no neighbours, so it is always squareful.

## Constraints

- `1 <= nums.length <= 12`
- `0 <= nums[i] <= 10^9`
