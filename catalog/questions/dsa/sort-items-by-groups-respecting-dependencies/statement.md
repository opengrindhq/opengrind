There are `n` items, numbered from 0 to `n - 1`, and `m` groups, numbered from 0 to `m - 1`. Item `i` belongs to group `group[i]`. When `group[i]` is -1, the item has no group. A group may have no items.

`before_items[i]` lists the items that must come before item `i`. It may be empty.

Line up all `n` items so that:

- The items of each group stand together in one unbroken block. An item with no group can stand anywhere that doesn't split a block.
- Every item comes after all the items in its `before_items` list.

Return the line-up as a list. If several line-ups work, return any one of them. If none works, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 3 * 10^4`
- `1 <= m <= 3 * 10^4`
- `group.length == before_items.length == n`
- `-1 <= group[i] <= m - 1`
- `0 <= before_items[i].length <= n - 1`
- `0 <= before_items[i][j] <= n - 1`
- `before_items[i][j] != i`
- Each list in `before_items` has no repeated items.
