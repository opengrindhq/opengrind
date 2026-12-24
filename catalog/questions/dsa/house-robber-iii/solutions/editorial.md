## Try every choice

Opening a chest shuts its parent and its children. So a rich chest can cost more than it brings.

The tempting rule is to open the richest chest first. A root of 10 with two children of 9 breaks it. The 10 shuts both 9s, and together they hold 18.

So we try both choices at every chest. Open it, and go on from its grandchildren. Skip it, and go on from its children. Keep the larger total.

The picture below does this on the fourth example, a tree of six chests. Watch for the orange boxes.

<figure data-figure="choices"></figure>

This is correct, because every allowed set of chests is reached by some run of choices. But six chests took nine boxes, and three of them were repeats.

It is worst when the chests form one long chain. There, each extra chest multiplies the work by about 1.6. A chain of 40 chests would take 268 million boxes. The time is exponential, within O(2^n). The space is O(h), where h is the height of the tree, for the calls waiting on each other.

## Pair of totals per chest

A chest is joined only to its parent and its children. So what happens inside a child's subtree matters to the parent in one way: was the child itself opened?

The picture below shows the root's two choices side by side.

<figure data-figure="two-answers"></figure>

Two totals from each child cover both cases:

- **Open this chest.** Both children must be skipped. Add this chest's gold to their two skipped totals.
- **Skip this chest.** Each child is free. Add the larger total of the left child to the larger total of the right child.

These sums need the children's totals first. So visit both children, then the chest. This is a post-order walk. Keeping the best answer for each subtree and building on it is called dynamic programming on a tree.

The picture below runs it on the same six chests. Watch chest 8. It gives 8 if opened and 2 if skipped. It hands up both, because an opened root can only use the 2.

<figure data-figure="totals"></figure>

Six chests, six steps, and none is visited twice.

### Why nothing is missed

Every plan for a subtree either opens its top chest or skips it. The two totals hold the best plan of each sort. The two children are not joined to each other, so each can use its own best without upsetting the other.

A chest with no children adds nothing for them, because a missing child gives 0 and 0.

### The usual mistake

A skipped chest does not force its children open. Two chests in a row may both be skipped. The picture below forces them open on the same tree. Watch the last step.

<figure data-figure="forced"></figure>

It returns 14, but the answer is 17. Adding up every other level of the tree makes the same mistake, and also gets 14 here.

### Cost

Each chest is visited once and does a few additions, so the time is O(n). The space is O(h), for the calls waiting on each other. In one long chain, h is n.
