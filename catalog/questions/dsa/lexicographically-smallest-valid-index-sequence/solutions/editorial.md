## Try the change at every letter

We may change one letter, but nobody tells us which. Spend the change too early and the other letters may no longer fit.

Suppose we knew which letter of `word2` could be changed. That letter then matches anything, and the others must match exactly. Scan `word1` from the left and fill each letter with the first index that works. An earlier index makes the list smaller, and it leaves more of `word1` for the letters after it.

We don't know the letter, so try each one and keep the smallest full list. The picture below does this for `badcbbc` and `abcc`, one try in each row. Watch the first row: it takes index 0, and then the last `c` has no index left.

<figure data-figure="each-change"></figure>

This is correct, but every try reads all of `word1`. With `n` letters in `word1` and `m` in `word2`, that is O(n × m) time. At the largest sizes it is about 90 billion steps. The lists take O(m) space.

## Latest starts, then a greedy scan

One scan is enough if we can decide on the spot whether to spend the change. Say index `i` holds the wrong letter. We may change it only if all the letters after it still match exactly, further right in `word1`.

So ask one question: what is the latest index where those letters can start? If it is after `i`, they fit. If not, they don't.

We can find every such index in one walk from the right. Match the last letter of `word2` as late as possible. Then match the letter before it as late as possible to the left of that, and so on. Each blue cell below is the latest index for its row, kept in the array `latest`.

<figure data-figure="latest"></figure>

The top row finds no index, so `abcc` can't be read from `badcbbc` exactly. We will need the change.

Now scan `word1` from the left. At each index there are three cases:

- **The letter matches.** Take the index.
- **It differs, the change is unspent, and the letters after it still fit.** Take the index and spend the change.
- **Anything else.** Pass over it.

For the second case, watch the marker in the picture below. It points at the blue cell one row down. At index 0 that cell is not further right, so we can't change the letter. At index 2 it is, so we can.

<figure data-figure="scan"></figure>

The first try in the slow approach took index 0 and failed at the very end. Here one comparison rules index 0 out at once.

### Why nothing is missed

We pass over an index only when no valid list can use it next. We take an index as soon as it can work, so each entry is as small as it can be.

Taking a match never hurts. Any valid list that uses a later index for that letter can use this one instead, and the change is still unspent. Spending the change on the first index that fits is right too. Waiting would put a larger index in that place, and the first difference decides.

The tempting mistake is to change the first letter that differs without checking what follows. On `word1 = "aba"`, `word2 = "bc"` it changes index 0, and then there is no `c` to find. The answer is `[1, 2]`.

Another mistake is to prefer an exact match when there is one. In `zzbzc`, the indices `[0, 2, 4]` spell `zbc` exactly. But `[0, 1, 4]` spells `zzc`, one letter off, and is smaller.

### Cost

The walk from the right reads each letter of `word1` at most once, and so does the scan. That is O(n + m) time. The array of latest indices takes O(m) space.
