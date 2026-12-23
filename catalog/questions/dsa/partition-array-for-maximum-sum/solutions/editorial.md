## Try every last piece, rescanning each one

A large value should lift as many neighbours as it can. But a piece can't be long everywhere, so where should the cuts go?

Cutting full pieces from the left looks natural. On `[5, 2, 8, 3]` with `k = 3` it gives 8 + 8 + 8, then 3, which is 27. Leaving the 5 alone gives 5 + 8 + 8 + 8 = 29. So no first cut is safe to pick without looking further.

Trying every split is safe, but each gap between two numbers is a cut or not. That makes up to 2^(n - 1) splits.

Look at the last piece instead. It holds 1 to `k` numbers. Whatever is in front of it is a shorter list with the same question. That part should be cut its own best way, because its total doesn't depend on the last piece.

So keep a row of boxes, where `best[i]` is the best total for the first `i` numbers. For each last piece:

`total = best[start] + length × largest`

Here `start` is how many numbers are in front of the piece. Box `i` keeps the largest total.

Step through the picture. The blue numbers are read to find the piece's largest. The orange box is what the part in front is worth, and the purple box is the one being filled. Watch box 4: the longest piece wins there, but only after the first two tries give 27 and 26.

<figure data-figure="last-piece"></figure>

### Why nothing is missed

Every split ends with some last piece, and we try each allowed length. The part in front is never better than its own box says. Filling from left to right means that box is already final.

### Cost

There are `n` boxes, at most `k` last pieces for each, and up to `k` numbers to read in each piece. That is O(n · k²) time. The boxes take O(n) space.

## Carry the largest value as the piece grows

The rescan reads the same numbers again and again. A last piece of 3 is the last piece of 2 with one more number in front.

So only one number is new. The largest of the longer piece is the old largest or that new number. Carry the largest along, and each longer piece costs one comparison.

Step through the picture. The code carries just one number and never stores the grid. The grid shows what that number was for each piece. Each row is one end for the last piece, and it fills from right to left. The blue number is the only one read. The pink cell is the largest before this step, and the blue cell is the largest after it. The totals and the boxes come out the same as before.

<figure data-figure="carry-largest"></figure>

This way of filling a table from smaller answers is called dynamic programming.

### Traps

Start the carried largest at 0 again for each new end. Otherwise a value from outside the piece leaks in.

Pieces of exactly `k` are allowed. On `[1, 5]` with `k = 2`, stopping one short gives 6, but the answer is 10.

The same goes for full pieces from the left. On `[1, 1, 9]` with `k = 2` they give 11, and the answer is 19.

Use a 64-bit type for the boxes and the products. Three values of 10^9 already add up to more than 32 bits hold.

### Cost

There are `n` boxes and at most `k` last pieces for each, with constant work per piece. That is O(n · k) time. The boxes take O(n) space.
