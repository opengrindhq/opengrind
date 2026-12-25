You are given a list `arr` of integers, none of them negative.

A run is one or more elements that sit next to each other in the list. The bitwise OR of a run is taken bit by bit: a bit is 1 when at least one element of the run has a 1 there. The OR of a single element is that element.

<figure data-figure="question"></figure>

Return how many different values appear as the OR of some run. A value that several runs give counts once.

## Constraints

- `1 <= arr.length <= 5 * 10^4`
- `0 <= arr[i] <= 10^9`
