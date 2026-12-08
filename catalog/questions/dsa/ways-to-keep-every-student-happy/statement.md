A class has `n` students, numbered from `0` to `n - 1`. Student `i` has a threshold, `nums[i]`.

A teacher picks a group of students. The group may be empty, and it may hold the whole class. How happy each student is depends on the group's size, which is the number of students picked:

- A picked student is happy when the group is larger than that student's threshold.
- A student who is not picked is happy when the group is smaller than that student's threshold.

Return the number of groups that leave every student happy. Two groups are different when they hold different students.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
