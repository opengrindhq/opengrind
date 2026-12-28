A class has `n` students, numbered from `0` to `n - 1`. Student `i` has a threshold, `nums[i]`. Several students may have the same threshold.

A teacher picks a group of students. The group may be empty, and it may be the whole class. Whether a student is happy depends on the size of the group:

- A picked student is happy when the group's size is larger than their threshold.
- A student who is not picked is happy when the group's size is smaller than their threshold.

<figure data-figure="question"></figure>

Return the number of groups that leave every student happy. Two groups are different when they hold different students.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
