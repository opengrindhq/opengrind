## Try every place to cut

Two choices are tangled together here: where to cut, and how to fix each piece. So first ask what one piece costs.

Pick a `d` that divides the piece's length, and write the piece in rows of `d` letters. Letters that are `d` apart now sit in the same column. So each group from the question is one column, and it must read the same from the top and from the bottom.

In a column, the top letter must equal the bottom one, the second must equal the second from the bottom, and so on. Each such pair that differs costs one change. No letter is in two pairs, so one change never fixes two of them.

The picture below prices the piece `abccab`. Watch the three ways of writing it, and how many changes each one needs.

<figure data-figure="piece-price"></figure>

A plain palindrome check only tries rows of one. It says `abccab` needs 2 changes, when it needs none.

Now try every cut. Choose where the first piece ends and work out its price. Then cut the rest into one piece fewer, in the same way. A piece needs two letters or more, so stop early enough to leave two for every later piece. The picture cuts `deedab` into two pieces. Blue is the first piece, and orange is the rest.

<figure data-figure="cut-tree"></figure>

It is correct, because every cut is one path down the tree. But there are C(n - k - 1, k - 1) ways to place the cuts. For 200 letters and 50 pieces that is more than 10^39. Each way compares at most about `n` letters for each divisor tried. The space is O(n) for the pieces being built.

## Price every piece first, then cut the string into k pieces

With more pieces, the tree keeps asking the same few questions. Cut `aabcbde` into three. Starting with `aa` and `bcb`, or with `aab` and `cb`, leaves the same rest, `de`. The tree works it out both times.

A question is only a place in the string and a number of pieces. So we answer each one once and keep the answer.

### Price every piece once

A piece's price depends only on where it starts and where it ends. So price all of them first, trying every `d` as before. A single letter has no `d` to try, so its price stays at ∞, which means not allowed.

Giving a single letter a price of 0 is the easy mistake. The test `abcd-single-letters` catches it. It cuts `abcd` into `a` and `bcd` for 1 change, but the answer is 2.

### Then choose only where the last piece starts

Take the first few letters of the string, called a prefix. In any cut of it, look at the last piece. Once we know where that piece starts, the letters before it are a shorter prefix with one piece fewer. We only need the best answer for that shorter prefix.

Keep these answers in a table, one row for each number of pieces. In a row, `best[end]` is the fewest changes for the first `end` letters. To fill a box of the next row, try every start for the last piece. Add that piece's price to the finished row's box for the letters before it, and keep the smallest sum.

<figure data-figure="last-piece"></figure>

For this string, one piece costs 2 changes, two pieces cost 1, and three pieces cost 3. So `k` means exactly `k`, and the best over all rows would be wrong for three pieces.

Building longer answers from saved shorter ones is called dynamic programming.

### Why nothing is missed

Take the best cut of a prefix. Its last piece starts somewhere, and we tried that start. The letters before it can't cost less than the finished row says. So no cut beats the sum we keep.

### Cost

There are about n² / 2 pieces. Pricing one compares at most half its letters for each `d` that divides its length. A length has about log n divisors on average, so all the prices take O(n³ log n) time. For 200 letters that is about 3 million comparisons.

Each of the `k` rows has up to `n` boxes, and each box tries up to `n` starts. That adds O(k · n²), which is never more than the prices, because `k` is at most `n / 2`. The grid of prices takes O(n²) space, and the two rows only O(n).
