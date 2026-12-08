You have a list of whole numbers. Each move picks one number from the list, deletes it, and earns points equal to its value.

Right after that delete, every number one less than the chosen value and every number one more than it is removed as well. Those removed numbers earn nothing. Other copies of the chosen value stay in the list.

Moves repeat for as long as you like. Return the most points you can earn in total.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 10^4`
