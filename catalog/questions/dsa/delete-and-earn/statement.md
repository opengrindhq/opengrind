You have a list of positive whole numbers. Each move picks one number from the list, deletes it, and earns points equal to its value.

That pick also deletes every number exactly one less and every number exactly one more. Those earn nothing. Other copies of the picked value stay in the list.

<figure data-figure="question"></figure>

Make as many moves as you like. Return the most points you can earn in total.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 10^4`
- Values may repeat, and the list is in no particular order.
