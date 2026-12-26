## Try every pair of values for each value

A small list can give a huge number of trees, because children can have children of their own. Drawing them all is hopeless, so we need to count without drawing.

Every tree has exactly one value on top. So count the trees for each top value `x`, then add the counts.

The value `x` alone is one tree. Every other tree has a left child and a right child that multiply to `x`. How many trees does one such pair give? The picture below puts 12 on top, with 2 on the left and 6 on the right.

<figure data-figure="one-pair"></figure>

Any tree for the left child goes with any tree for the right child. So a pair gives the two counts multiplied: 1 × 3 = 3. Swapping the children gives different trees, so the swapped pair is counted too.

Both children are at least 2, so each is smaller than its parent. Count the values from smallest to largest, and both children's counts are always ready.

The plain way to find the pairs is to try them all. Step through the picture, and watch how few cells turn green.

<figure data-figure="every-pair"></figure>

The answer is 1 + 1 + 3 + 7 = 12. It is right, but slow. With `n` values, each one tries `n × n` pairs, so the time is O(n³). For 1,000 values that is a billion checks. The counts take O(n) space.

## Divide to find the right child

Once the left child `a` is chosen, the right child has no choice: it must be `b = x / a`. So we don't search for it. We divide, then look `b` up in a hash map, a table that finds a value's count in one step.

Step through the picture. Watch the three ways a left child can go: it doesn't divide `x`, the right child isn't in the list, or the pair counts.

<figure data-figure="divide"></figure>

This saves the whole inner loop, one factor of `n`. Reusing the counts of smaller values like this is called dynamic programming.

### Why it's correct

Every tree with children has one left child, and the loop tries each smaller value as the left child once. So each tree is counted, and none is counted twice. The swapped pair turns up by itself when the loop reaches the other child.

### Two easy mistakes

The first is counting each pair once, as if order didn't matter. The list `[2, 3, 6]` catches it.

<figure data-figure="one-order"></figure>

The second is skipping a value paired with itself. The list `[6, 36]` catches it. With equal children there is no swap, and the right loop meets this pair once.

<figure data-figure="no-square"></figure>

Two more things need care. The list may not be sorted, so sort it first. Counts also grow large, so keep every count modulo 1000000007. Two counts below that can multiply to nearly 10^18, so multiply them in 64 bits. JavaScript needs `BigInt` for the same reason.

### Cost

Each value tries only the smaller ones, about `n²/2` divisions and lookups in all. That is O(n²) time, and sorting takes less. The hash map holds one count per value, so the space is O(n).
