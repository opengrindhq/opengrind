## Check every piece

"1100" has two zeroes and two ones, yet nothing in it is balanced. The ones come first. So counting characters is not enough: their order matters too.

A balanced piece can look only one way. Its first half is all zeroes and its second half is all ones. The simplest approach is to cut out every piece of even length and test for that shape.

The picture below does this on `s = "00100111"`. The grid has a cell for every piece: the row is where it starts and the column is where it ends. Each step checks one row.

<figure data-figure="every-piece"></figure>

It is correct, because no piece of even length is skipped, and one of odd length can't be balanced. There are O(n²) pieces, and each takes up to O(n) time to build and compare. That is O(n³) time and O(n) space.

With at most 50 characters, this is fast enough to pass. But almost every cell in the grid was crossed out. We can go straight to the few places that matter.

## Pair each zero block with the one block after it

Any balanced piece that isn't empty holds zeroes, then ones. So it changes from `0` to `1` exactly once, at its middle. Those changes are the only places to look.

Call a stretch of equal characters, as long as it can be, a block. The picture below takes one change, from a block of two zeroes to a block of three ones. Step through it and watch which side runs out first.

<figure data-figure="one-change"></figure>

The piece takes the same number of characters from each side. It grows until the shorter block runs out. So the longest piece at this change is twice as long as the shorter block.

That gives two short loops. The first measures the blocks. The second looks at each pair of neighbours, and keeps the best when the pair is zeroes, then ones.

The picture below runs both on `00100111` again. The grid had sixteen pieces to check. Here there are four blocks, so only three pairs.

<figure data-figure="blocks"></figure>

### Why nothing is missed

A balanced piece can't reach past the two blocks at its change. One more character on either side would be a one before the zeroes, or a zero after the ones. So each piece belongs to one pair of blocks, and the shorter block caps it.

Taking the longer block goes wrong. On `"001111"` it gives 8, which is more than the whole string holds. The answer is 4. The order of the pair matters too. On `"1100"`, matching ones with the zeroes after them gives 4, but the answer is 0.

### Cost

Measuring the blocks reads each character once, and there are at most `n` blocks to pair. So this is O(n) time. The list of blocks takes O(n) space, when the characters keep alternating.

Only two neighbouring lengths are ever compared, so the list can go. Keep a count of the zeroes in the last zero block and a count of the ones since. Start both again when a zero follows a one. That is still O(n) time, with O(1) space. Measuring stretches of equal characters like this is called run-length grouping.
