## Count every window

A stretch of `k` blocks that starts at position `s` covers positions `s` to `s + k - 1`. Count the white blocks in each one and keep the smallest count. The answer is that smallest count, because painting exactly those whites makes that stretch all black.

Each window needs up to `k` looks at its blocks, and there are about `n` windows, so this takes O(n·k) time and O(1) extra space. With at most 100 blocks that is at most about ten thousand steps, so this approach is fast enough here.

## Slide the window and update the count

The windows next to each other differ by only two blocks. Moving from the window at `s` to the window at `s + 1` takes away block `s` and adds block `s + k`. So the count changes by at most one, and you never need to recount.

Count the first window once. Then, for each new block, add one if it is white, take one away if the block that just left was white, and keep the lowest count seen.

On `blocks = "BWWBBW"` with `k = 3`:

| Start | Window | Whites | Lowest |
|---|---|---|---|
| 0 | B W W | 2 | 2 |
| 1 | W W B | 2 | 2 |
| 2 | W B B | 1 | 1 |
| 3 | B B W | 1 | 1 |

The lowest count is 1, so the answer is 1.

Each block is looked at a constant number of times, so this takes O(n) time and O(1) extra space.
