One pair alone is easy: repaint the cheaper sock. The hard part is that pairs share socks. Repainting a sock to suit one pair can break another, so pairs can't be settled one at a time.

## Group the socks, then keep the best color

Suppose sock 0 must match sock 2, and sock 0 must also match sock 4. Then 2 and 4 must match too, even if no pair says so. Socks linked through any chain of pairs form a group, and the whole group ends in one color. No pair crosses between groups, so each group can be solved alone.

That leaves two questions. Which socks are in each group? And which color should each group keep?

### Find the groups

Give each sock a parent, at first itself. Following parents always ends at a root, the one sock that stands for its group. For each pair, find both roots. If they differ, point one root at the other, and the two groups become one. This is **union-find**.

The picture below reads the pairs from the question's picture. Watch the third pair: it changes the parent of a root, not of the sock the pair names.

<figure data-figure="join"></figure>

### Choose the color

Now take one group. It's tempting to keep the color that the most socks already have. The picture below tries that on a group of three.

<figure data-figure="most-socks"></figure>

The rule pays 10 where 2 is enough. What matters is the price of the socks, not how many there are.

So count money instead. Start from the cost of repainting the whole group. Keeping a color takes back the cost of every sock that already has it. **The group's bill is its whole cost minus what the kept color saves, so keep the color that saves the most.**

First, add up the savings. Each sock's cost joins the total for its color, inside its own group. Watch color 8: it appears in two groups, and gets a separate total in each.

<figure data-figure="add-up"></figure>

Then settle the groups one by one. In the first group, sock 2 is the most expensive sock, at 60. Yet color 7 wins, because its two socks save 70 together.

<figure data-figure="keep-best"></figure>

The three groups cost 60, 20 and 0, so the answer is 80.

### Why it's correct

Every sock in a group must end in one color, so the only choice is which color. Once it's chosen, the socks that don't have it must be repainted, and the others needn't be. That makes the bill exact. The smallest bill comes from the largest saving.

You may paint with a color no sock in the group has. That saves nothing, so it never beats keeping one that is there.

A near-miss is to group each sock by `parent[i]` and skip the walk to the root. In `star-hub`, all five socks are one group, but the parents still form a chain when the pairs are done. That splits the group, and the result is 4, not 9.

### Cost

Let `n` be the number of socks and `m` the number of pairs. Each find also points the socks it passes nearer the root, so walks stay short: O(log n) each on average. There are two finds for each pair and one for each sock. Adding up the totals takes one step per sock. Together that is O((n + m) log n) time.

The parents take O(n) space. The totals do too, because each sock adds at most one entry.
