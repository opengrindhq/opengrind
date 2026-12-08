## Swap the ends of each block's head

Cut the string into blocks of `2k` letters, starting at index 0, 2k, 4k and so on. Inside each block, only the first `k` letters flip. If a block has fewer than `k` letters, which can only happen at the end of the string, all of its letters flip. The rest of the block stays in order.

For one block, put a left pointer on its first letter and a right pointer on the letter that should be the block's last flipped one. Swap the two letters, move the left pointer right and the right pointer left, and repeat until they meet. Compute the right pointer as the smaller of the block's `k`-th letter and the string's last letter, so a short block stops at the end of the string.

On the first example, `lighthouse` with `k = 3`:

| Block | Letters | Flipped part | Result |
|---|---|---|---|
| 1 | `lighth` (six letters) | `lig` becomes `gil` | `gil` + `hth` |
| 2 | `ouse` (four letters) | `ous` becomes `suo` | `suo` + `e` |

Joined together, the answer is `gilhthsuoe`.

Each letter is in at most one flipped stretch, so the swaps add up to at most `n / 2`. Time is O(n). The list copy takes O(n) space, since Python strings can't change in place.
