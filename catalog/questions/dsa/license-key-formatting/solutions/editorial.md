## Insert dashes one at a time

The old dashes tell us nothing, so remove them and make the letters uppercase. What is hard is where the new dashes go. The first block may be short, and at the start we don't know how short.

The end is easier. The last block must have exactly `k` characters, so a dash belongs `k` characters before the end. The next dash belongs `k` characters before that one. Stop when `k` or fewer characters are left in front: they are the first block.

The picture below does this on `b7-tK4m-q` with `k = 2`. Watch the bottom row: one new dash, but the whole string is written again.

<figure data-figure="insert"></figure>

Every dash lands in the right place. The position is still correct after an insert, because the new dash only shifts the characters to its right.

The cost is the copying. There are about `n / k` dashes, and each one copies up to `2n` characters. That is O(n² / k) time and O(n) space. With `k = 1` and 100,000 characters, it copies billions of characters to add single dashes.

## Group from the right

The places were right. Only the copying was wasted. So don't touch the string: cut the blocks out of it, and join them once at the end.

The cutting still starts from the right, for the same reason. **Only the first block may be short, so every block counted from the end is a full one.** The first block then takes whatever is left.

Keep `end`, the number of characters still uncut. Each pass cuts the block from `end - k` up to `end`, then lowers `end` by `k`. The picture below runs it on the same key. Watch the green part grow from the right.

<figure data-figure="cut"></figure>

The blocks come out last one first, so reverse the list before joining it with dashes.

### Why it is correct

While more than `k` characters are left, the block being cut has something in front of it. It can't be the first block, so it must have exactly `k` characters, and that is what we cut. When `k` or fewer are left, they are the first block. The loop only runs while something is left, so that block is never empty.

Three details matter:

- **Cut from the right, not the left.** From the left, the short block lands at the end. The picture after this list shows it. `left-first-trap` catches this: `abcde` with `k = 2` gives `AB-CD-E`, not `A-BC-DE`.
- **Stop the last cut at the front.** `end - k` can be below 0, so use `max(0, end - k)`.
- **Watch for an empty first block.** Another way is to cut `length % k` characters for the first block. When `k` divides the length, that is 0 characters. Joining the empty block puts a dash at the front, and `exact-multiple` gives `-QWERT-Y1234`.

<figure data-figure="cut-left"></figure>

### Cost

Each character is copied a fixed number of times: into the cleaned key, into its block, and into the answer. That is O(n) time. The cleaned key and the blocks take O(n) space.
