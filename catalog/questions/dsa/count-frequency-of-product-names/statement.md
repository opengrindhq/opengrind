Given a list of product names, count how many times each unique name appears. Return the names grouped by that count.

Each group holds the names that appear the same number of times. Order the groups by that count, smallest first. Inside a group, sort the names alphabetically by character code, so uppercase letters come before lowercase ones. Names are compared exactly, so upper and lower case letters make different names.

Return the list of groups.

## Constraints

- `1 <= names.length <= 10^5`
- Each name is 1 to 10 letters, from `a` to `z` or `A` to `Z`.
