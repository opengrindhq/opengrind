Think of `nums` as the heights of a landscape, read from left to right. Neighbouring positions with equal values form one group. A value with no equal neighbour is a group of its own.

For each group, look at the value just before it and the value just after it.

- The group is a **hill** when both of those values are smaller than the group's value.
- The group is a **valley** when both of them are larger.
- A group at the start or the end of the list has nothing on one side, so it is neither.

Each group counts once, however many positions it covers. The same value can appear again later, in a separate group.

Return the total number of hills and valleys.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
