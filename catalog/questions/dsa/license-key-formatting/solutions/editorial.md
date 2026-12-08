## Insert dashes one at a time

Remove the dashes from the key and make the letters uppercase. Then the last block must have exactly `k` characters, so put a dash `k` characters from the end. Move `k` characters further left and put another dash there, and keep going until the position reaches the front. The block at the front is whatever is left, so it is never longer than `k`.

Each insert copies the whole string again. With about `n / k` inserts on a string of length `n`, this is O(n² / k) time and O(n) space. It is correct, and it is simple to write.

## Group from the right

Remove the dashes and uppercase the key as before. Now cut blocks from the end. Each cut takes the last `k` characters that remain, and it stops when nothing is left. Whatever is left at the front is shorter than or equal to `k`, which is exactly the rule for the first block.

Cutting from the right gives the blocks in reverse order, so reverse them and join with dashes. This is O(n) time and O(n) space.

On the second example, `s = "x-1-y-22"` with `k = 4`, the cleaned key is `X1Y22`, which has 5 characters:

- Cut from the end: `1Y22` (characters 1 to 4), leaving `X`.
- The cut stops when the start is reached, so the last cut is `X`.
- Reverse the two blocks and join: `X` then `1Y22`, giving `X-1Y22`.
