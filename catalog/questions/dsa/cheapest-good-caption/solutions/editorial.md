## Try every way to cut it into blocks

Changing one letter is easy to price. The hard part is that letters don't choose alone. Every run must be three long, so each choice ties the next ones.

So think in blocks. A good caption is a row of blocks, each of one letter and at least three long.

Once the cuts are fixed, every block picks its own letter. Put its letters in alphabetical order and take the middle one, or the earlier of two. Each step away from the middle helps at most half of the letters and hurts the rest.

That leaves the cuts. Try every length for the first block, then solve what is left the same way. The picture below cuts `cdcdcdcd`. Each line down is a first block, with its price.

<figure data-figure="cuts"></figure>

It is correct, because no cut is skipped. But the number of cuts more than doubles with every two letters. Eight letters have 4 cuts, and 50 letters have about 39 million. That is O(2ⁿ) time at most. The pieces held while cutting take O(n²) space.

## Cheapest finish from the right, then rebuild

Most of that work is repeated. The same last letters are finished again for every way of cutting the letters before them.

What does the rest of the caption need to know about the part already written? Only two things: the last letter, and whether its run has one, two, or three and more. A run of three and a run of thirty are both free to end.

So ask one question for each position and each such run: what is the least the remaining letters can cost? That is 26 letters times 3 run lengths, or 78 boxes for each position.

### Fill the boxes from the last letter

Each box adds the cost of one letter to a box one position later, so we fill from the right.

- After a run of one or two, there is no choice: write the same letter again.
- After three or more, write the same letter again or start a different one. Keep the smaller sum.

Past the last letter, a run of three or more costs 0. A shorter run is not allowed, so it costs infinity.

The picture below fills the boxes for `cdcdcdcd`. Watch line `ccc+`, the one with a choice.

<figure data-figure="fill"></figure>

Solving small questions once and building on their answers is called dynamic programming.

### Read the caption out from the left

The first letter starts a run, and the cheapest start costs 3 in all. Now walk from the left with that amount to pay. At each position, take the earliest letter whose cost plus its next box is exactly what is left. Watch letter 3, where c and d both fit.

<figure data-figure="walk"></figure>

### Why it is right

Every good caption follows the two rules above, so no box misses a cheaper finish. On the walk, a letter that fits can always be finished at the best cost. The first place where two captions differ decides dictionary order. So taking the earliest letter that fits, from the left, gives the first answer.

The end matters too. If a short run past the last letter costs 0, `cccab` becomes `cccaa`. That costs only 1, but it ends on two a's. The answer is `ccccc`.

### Cost

Starting a different letter needs the cheapest start among the other 25. Keep the best and the second-best start for each position, and every box takes constant work. That is 78 boxes for each of `n` positions, so O(n) time. The walk needs every box, so it takes O(n) space.
