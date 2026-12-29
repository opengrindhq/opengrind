## Try every last merge

Each merge changes the row, and its color decides what later merges cost. So we can't tell which merge should come first.

Look at the end instead. Whatever the order, one merge comes last. By then the row is two potions: one made from a left block, one from a right block. A block is a run of neighbouring potions.

We don't know where that split falls, so try every place. Work out the least smoke for the left block and the right block in the same way. Then add the smoke of the last merge, and keep the smallest total. A block of one potion makes no smoke.

The picture below does this for `[94, 10, 9]`. Each box is a block. At the last step, look for boxes that ask for the same block again.

<figure data-figure="every-split"></figure>

It is correct, because every order has some last merge. But the repeats grow fast. Each extra potion triples the number of boxes, so `n` potions take O(3ⁿ) time. The calls go at most `n` deep, which is O(n) space.

## Best split for every block

There are not many different blocks. A block is only a first potion and a last one, so a row of `n` has about `n²/2` of them. Work each one out once and write it down.

That is safe only if the order used inside a block doesn't matter outside it. The picture below merges the same three potions in two orders.

<figure data-figure="same-color"></figure>

So a block ends as the sum of its colors, wrapped at 100, whatever the order. The last merge multiplies two fixed colors, and each side can be made with its own least smoke.

Both sides of a block are shorter than the block. So fill a table from short blocks to long ones. The picture below does it for the fourth example, `[94, 10, 9, 92]`. Watch the blue and orange cells: they are always filled before they are read. The top right cell is the whole row.

<figure data-figure="blocks"></figure>

Filling a table of blocks from short to long is called interval dynamic programming.

### The color of a block

Adding up a block's colors each time would be slow. Keep running totals from the left instead, called prefix sums: 0, 94, 104, 113, 205. Potions 1 to 2 add up to 113 − 94 = 19. Potions 0 to 1 add up to 104 − 0 = 104, which wraps to 4.

Don't forget to wrap. On `[99, 99, 99]`, two potions become color 98, not 198. The answer is 9801 + 98 × 99 = 19503. Without the wrap it comes out as 29403.

### Why not take the cheapest merge first?

It is tempting to make the merge with the least smoke each time. The picture below tries it on the same row.

<figure data-figure="cheapest-now"></figure>

A big color costs a lot in every merge until it wraps. The cheapest merge can use up the small neighbour that would have wrapped it. `[94, 10, 9]` fails the same way: this rule gives 1876, and the answer is 976.

### Cost

There are about `n²/2` blocks, and each tries fewer than `n` places for its last merge. That is O(n³) time, about 170,000 tries for 100 potions. The table takes O(n²) space.
