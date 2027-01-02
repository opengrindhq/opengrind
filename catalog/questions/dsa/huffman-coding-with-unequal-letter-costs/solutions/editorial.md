## Price every code tree

Short codes are quick, but there is only one A. Using it as a code rules out every other code that starts with A. So making one symbol quick makes others slow.

Codes like these form a tree. Each position is a string, and it can split into two: one with an A added, one with a B added. No code may start another, so every code must be a leaf, a position that doesn't split.

Once the tree is chosen, the rest is easy. Give the quickest code to the likeliest symbol, the next quickest to the next likeliest, and so on. Swapping any two would only add time.

So try every tree with `n` leaves. The picture below prices the five trees for the last example, `[0.25, 0.375, 0.125, 0.25]`. Watch the codes' times: BB is shorter than AAA, yet it takes longer.

<figure data-figure="every-tree"></figure>

Nothing is missed, because every useful set of codes is one of these trees. A position with only one child wastes a letter, so we never need one.

The number of trees grows about four times with each new symbol. That is O(4^n) time, far too slow for 50 symbols. Space is O(n²) for the codes.

## Fill the tree one time unit at a time

Ordinary Huffman coding merges the two least likely groups again and again. Here that can fail. Its merges assume both letters take equal time. On `[0.25, 0.25, 0.2, 0.15, 0.15]` it gives 3.35 even when each merge gives the A to the likelier group. The answer is 3.3.

We need another way to add up the cost. The picture below takes the best tree from before and adds its cost in two directions.

<figure data-figure="by-unit"></figure>

So each unit of time costs the probability still being sent. To add that up, we don't need the tree's whole shape. Three counts are enough:

- how many symbols already have codes
- how many positions are free now
- how many positions are free one unit later

In each unit, choose how many free positions split. The others become codes for the likeliest symbols still without one. A split frees its A child one unit later and its B child two units later. Then move on one unit, and pay for everyone unfinished.

Different choices can lead to the same three counts. What is still to pay depends only on those counts, so solve each one once and remember it. This is dynamic programming.

Step through the picture. Each box holds the three counts, then the least cost from there. The purple box is being solved, and the blue one is what it leads to. Orange symbols are still being sent.

<figure data-figure="fill"></figure>

### Why it's correct

Every tree is one series of choices, and every choice that can still finish is tried. Giving free positions to the likeliest symbols is safe, because a likelier symbol should never finish later.

Each split adds one position. So done symbols plus positions may never pass `n`, and that limits the splits. Running out of positions early is the other dead end. It must cost infinity, not 0. Returning 0 there gives 0.3 on `[0.7, 0.3]`, where the answer is 1.3.

### Cost

There are O(n³) sets of counts, and each tries at most `n` splits. That is O(n⁴) time and O(n³) space. The limit on positions keeps the real count far lower, so 50 symbols finish quickly.
