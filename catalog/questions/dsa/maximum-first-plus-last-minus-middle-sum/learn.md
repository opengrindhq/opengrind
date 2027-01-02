## Pattern

Prefix sums with a running maximum: split the value into a part for the start and a part for the end, then walk once and keep the largest start part.

## Key insight

When the end moves right, every earlier start changes by the same amount, so their order never changes. The start with the largest element plus prefix sum through it is the best partner for every later end.

## Questions that lead there

1. Show `question`. What raises a subarray's value, and what lowers it? What does a negative middle do?
2. How would you find the best subarray with no cleverness at all? Show `every-pair`, then step through it.
3. How many subarrays is that for 100,000 elements?
4. Fix the end. What does one start add to the value? Show `same-change`, the first start only.
5. The end moves one to the right. What happens to the middle, and to what the start adds?
6. Now add a second start. Can the first one ever catch it? Show the second row.
7. So how many starts do we need to remember?
8. Which one number tells us which start is ahead, whatever the end is? Show the start values.
9. At each end, what do we do first: score it, or compare its start value with the carried one? Show `one-walk`, then step through it.
10. In that walk, when is an element better off alone?

## Traps

- **Forgetting single elements.** Ask: "Which subarray is best when every pair adds up to less than one of its elements?" Let them run `all-negative-triple`.
- **Starting the best start at zero.** Ask: "Which element does that zero stand for?" Let them run `two-items`.
- **Comparing before scoring.** Ask: "If you update the carried start first, which element might this end be paired with?" Let them run `example-1`.
- **Carrying the largest element.** Ask: "Does the largest element always make the best start, once the middle counts?" Let them run `unsorted-mix`.
- **A middle sum that includes an end.** Ask: "Which prefix sum stops just before the end?" Let them run `heavy-middle`.

## Prerequisites

- Prefix sums: the sum of any stretch as one subtraction.
- Walking a list while keeping the largest value seen.
