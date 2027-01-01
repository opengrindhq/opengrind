Given a list of product names, count how many times each distinct name appears. Put the names that appear the same number of times in one group.

Return the groups in order of their count, smallest first. Inside a group, sort the names by character code, so uppercase letters come before lowercase ones.

Names are compared exactly, so `Pen` and `pen` are different names.

<figure data-figure="question"></figure>

## Constraints

- `1 <= names.length <= 10^5`
- Each name is 1 to 10 letters, from `a` to `z` or `A` to `Z`.
