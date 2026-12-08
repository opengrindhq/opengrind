There are `n` items, numbered from 0 to `n - 1`, and `m` groups, numbered from 0 to `m - 1`. Item `i` belongs to group `group[i]`, or to no group when `group[i]` is -1. A group may have no items.

`before_items[i]` lists the items that must appear before item `i` in the final line-up. Such a list may be empty.

Line up all `n` items so that:

- The items of each group form one unbroken block. Items without a group are not bound by this rule.
- Every item comes after all of the items listed for it in `before_items`.

Return one valid line-up as a list. If no line-up can satisfy both rules, return an empty list. When several line-ups are valid, any one of them is accepted.

## Constraints

- `1 <= m <= n <= 3 * 10^4`
- `group.length == n`
- `-1 <= group[i] <= m - 1`
- `0 <= before_items[i].length <= n - 1`
- `0 <= before_items[i][j] <= n - 1`
- `before_items[i][j] != i`
- Each list in `before_items` has no repeated items.
