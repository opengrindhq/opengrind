There are `n` people, labelled `0` to `n - 1`. Person `i` asks to be in a group of exactly `group_sizes[i]` people.

Split everyone into groups, so that each person is in exactly one group and that group has the size they asked for. Several groups can have the same size.

Return the groups as a list of lists of labels. The input always allows at least one valid split, and any valid split is accepted. The order of the groups doesn't matter, nor does the order of the people inside a group.

The picture shows the last example, with one valid answer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 500`, where `n` is the length of `group_sizes`
- `1 <= group_sizes[i] <= n`
