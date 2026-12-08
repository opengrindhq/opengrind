There are `n` people, labelled `0` to `n - 1`. Each person has asked for a group of a particular size. Person `i` asks for a group of `group_sizes[i]` people.

Split everyone into groups so that each person is in exactly one group, and that group has exactly as many people as the person asked for. Return the groups as a list of lists of labels.

Any valid split is accepted. The order of the groups, and the order of the people inside each group, do not matter. The input always allows at least one valid split.

## Constraints

- `1 <= n <= 500`, where `n` is the length of `group_sizes`
- `1 <= group_sizes[i] <= n`
