You are given `grades`, the grades of a set of students. Split all the students into groups, so that each student is in exactly one group and no group is empty. You may pick the students of a group from anywhere in the list.

The groups are in order, from first to last. Each group must beat the one before it on both counts:

- its total of grades is strictly larger;
- its number of students is strictly larger.

Return the largest number of groups you can form. Grades can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= grades.length <= 10^5`
- `1 <= grades[i] <= 10^5`
