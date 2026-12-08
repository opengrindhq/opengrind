You have a row of groups, each with a size, and a list of elements, each with a value.

Give every group one element. An element fits a group when the group's size is divisible by the element's value. If several elements fit a group, give it the one with the smallest index. If no element fits, the group gets -1.

One element can be given to any number of groups.

Return a list where entry `i` is the index of the element given to group `i`, or -1 if no element fits group `i`.

## Constraints

- `1 <= groups.length <= 10^5`
- `1 <= elements.length <= 10^5`
- `1 <= groups[i] <= 10^5`
- `1 <= elements[i] <= 10^5`
