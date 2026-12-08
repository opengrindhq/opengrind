Call a binary tree even-odd when each level, counted from 0 at the top, follows one rule that depends on that level's number.

- Even-numbered levels hold only odd values, and read left to right the values climb without repeats.
- Odd-numbered levels hold only even values, and read left to right the values drop without repeats.

Take the root of a tree and report whether the whole tree is even-odd: answer `true` or `false`.

## Constraints

- The tree has between 1 and 10^5 nodes.
- Each node value is between 1 and 10^6.
