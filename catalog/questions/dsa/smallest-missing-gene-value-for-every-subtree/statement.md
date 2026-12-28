A family tree has `n` people, numbered 0 to `n - 1`, with person 0 at the top. `parents[i]` is the parent of person `i`, and `parents[0]` is -1. Each person carries one gene value, `nums[i]`, and no two people share a value.

A person's family is that person and all their descendants. For each person, find the smallest positive integer that nobody in their family carries.

Return a list whose entry `i` is that number for person `i`.

The picture shows the fourth example, with the tree on its side and person 0 at the left. The box `2 p1` is person 1, who has gene value 2. Person 1's family is tinted. It carries 2, 5, 1, 4 and 3, so the answer for person 1 is 6.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^5`, where `n` is the length of both `parents` and `nums`
- `parents[0] == -1`, and `0 <= parents[i] <= n - 1` for every other `i`
- `parents` describes a valid tree rooted at person 0
- `1 <= nums[i] <= 10^5`
- Every value in `nums` is different
