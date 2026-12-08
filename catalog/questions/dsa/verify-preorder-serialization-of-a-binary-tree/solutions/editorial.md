## Collapse leaves until one place is left

A real value followed by two `#` is a leaf: a node with no children. Replace those three items with a single `#`, which is the empty place where the leaf used to hang. Repeat until nothing matches. The listing is valid exactly when one `#` is left.

This is correct, because collapsing a leaf never changes the shape of the rest of the tree. The cost is in the repeats. Each collapse can create a new leaf earlier in the list, so each one starts a fresh scan, and the scans add up to O(n²) time. Each replacement also copies part of the list, so the space is O(n).

## Count the waiting places

Read the items from left to right and keep one number: how many places are still waiting to be filled. At the start there is one place, for the root. Each item fills one waiting place. A real value also opens two new places for its children, so it adds two. A `#` adds nothing.

Two rules decide the answer. If a place is needed when the count is already zero, the item has nowhere to go, and the listing is invalid. At the end, the count must be exactly zero.

Take `8,3,#,#,#`. The count starts at 1.

| Item | Waiting before | Waiting after |
|---|---|---|
| 8 | 1 | 2 |
| 3 | 2 | 3 |
| # | 3 | 2 |
| # | 2 | 1 |
| # | 1 | 0 |

The count never hits zero early and ends at zero, so the listing is valid.

Each item is read once and the count is one number, so this takes O(n) time and O(1) space.
