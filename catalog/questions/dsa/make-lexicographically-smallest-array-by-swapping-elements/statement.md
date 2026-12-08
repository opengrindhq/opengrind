You receive a list of whole numbers, each at least 1, and a cap called `limit`.

Any two positions may trade their values as long as those two values differ by no more than the cap. Trades may be repeated any number of times.

Lists are compared from the front. Find the earliest position where two lists disagree. The list holding the smaller value there is the smaller list.

Return the smallest list that can be reached from the input.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= limit <= 10^9`
