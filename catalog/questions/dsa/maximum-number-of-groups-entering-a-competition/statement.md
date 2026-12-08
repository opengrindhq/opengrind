You are given `grades`, the grades of a set of students. Split every student into groups, so that each group has at least one student and each student is in exactly one group.

The groups are numbered from first to last. Each group must beat the one before it on both counts:

- the total of the grades in the group is strictly larger than the total in the group before it;
- the number of students in the group is strictly larger than the number in the group before it.

Return the largest number of groups you can form.

## Constraints

- `1 <= grades.length <= 10^5`
- `1 <= grades[i] <= 10^5`
