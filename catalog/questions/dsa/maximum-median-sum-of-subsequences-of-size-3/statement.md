A list of integers called `nums` has a size divisible by 3.

Round after round, pick any three values still in the list, record the middle one of those three once they are sorted, and remove all three. Stop when the list is empty. Report the highest total of recorded middle values you can reach.

## Constraints

- `3 <= nums.length <= 99999`
- `nums.length` is a multiple of 3
- `-10^9 <= nums[i] <= 10^9`
