## Expand everything

Build the whole decrypted string from the pieces, then return the character at position K. It is correct and easy to write, but the decrypted string can be 10^15 characters long, so it needs time and memory far beyond any limit. Time O(M), space O(M), where M is that length.

## Walk the pieces

Read the encrypted string from left to right. Each piece gives a letter run and a count, so its block has length (letters) times (count). Keep the total length of the blocks already read. For each block, check whether K is at most the total including this block. The first block that passes holds K. Its letters start right after the earlier total, so the position inside the block is K minus the earlier total minus one, taken modulo the letter count, because the block repeats.

Each character of the encrypted string is read once, so the time is O(n) for n characters, and the extra space is O(1).

## Walkthrough

For `ab2cd1` with K equal to 5, the decrypted string is ababcd.

| Block | Count | Block length | Total after | Holds K? |
|---|---|---|---|---|
| ab | 2 | 4 | 4 | no, K is past 4 |
| cd | 1 | 2 | 6 | yes |

The position inside cd is 5 minus 4 minus 1, which is 0, so the letter is c.
