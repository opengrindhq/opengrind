Given two strings `s` and `t`, find how many blocks of consecutive characters in `s` cannot fit `t` inside them with its letters kept in order.

A block is identified by its start and end positions, so two blocks with the same letters at different places count as two. Letters of `t` may be separated by any other letters inside the block.

Return that count of blocks.

## Constraints

- `1 <= len(s) <= 2000`
- `1 <= len(t) <= 50`
- `s` and `t` contain only lowercase English letters.
