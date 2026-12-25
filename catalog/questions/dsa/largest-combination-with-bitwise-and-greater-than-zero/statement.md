You are given a list of positive whole numbers, `candidates`. Return the size of the largest group of them whose bitwise AND is greater than 0.

The AND of a group is worked out in binary, one place at a time. A place holds a 1 in the result only when every number in the group has a 1 there. The AND of a single number is the number itself.

A group has at least one number, and its members can come from anywhere in the list. A value that appears twice counts as two numbers, and a group may hold both.

<figure data-figure="question"></figure>

## Constraints

- `1 <= candidates.length <= 10^5`
- `1 <= candidates[i] <= 10^7`
