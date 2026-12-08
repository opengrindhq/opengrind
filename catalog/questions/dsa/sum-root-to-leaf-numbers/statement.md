A binary tree holds one digit, from 0 to 9, in each node.

Every path that starts at the root and ends at a leaf spells a number: read the digits from the root down to the leaf. A leaf is a node with no children. A leading zero does not change a number, so a path that reads 0 then 3 spells the number 3.

Return the total of the numbers spelled by all the root-to-leaf paths.

## Constraints

- `1 <= number of nodes <= 1000`
- `0 <= value of each node <= 9`
- The total fits in a 32-bit signed integer.
