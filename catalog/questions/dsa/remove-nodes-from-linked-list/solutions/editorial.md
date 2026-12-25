## Scan the rest of the list for each node

Whether a node stays depends on every value after it, and a node can see only the next one. A greater value may sit many nodes away.

The simplest way is to look at them all. Copy the values into an array. For each value, find the largest value after it. If that one is greater, the node goes. If not, no later value is greater, so the node stays.

The picture below walks the first example from the front. Watch how much of the row is shaded at each step: that is what the step has to look at.

<figure data-figure="scan-ahead"></figure>

This is correct, because every later value is looked at. But 100,000 nodes make about 5 billion looks. That is O(n²) time, which is too slow. The copy and the kept values take O(n) space.

Look at the bottom row again: 7, 6, 6, 6, 2, 0. Neighbours are nearly the same, yet each was worked out from scratch.

## Reverse, keep the running largest, reverse back

Start from the other end. Nothing comes after the last node, so it always stays.

Now step one node to the left. The values after this node are the ones we have already passed. So the largest value seen so far is the largest value after this node, and one comparison decides it.

The links lead only forward, so first we turn them round. Take each node off the front of the list and put it at the front of a second list. Save the next node before changing a link, or the rest of the list is lost.

<figure data-figure="turn-links"></figure>

Then walk from the old last node, keeping the largest value seen so far. This is called a running maximum. A node smaller than it goes. Any other node stays, becomes the new largest, and joins the front of the kept list.

The picture below does this on the same example. The bottom row is the one from before, but now it fills from the right. Each number is passed on from the step before, with no scan.

<figure data-figure="walk-back"></figure>

### Why it is correct

At each node, `largest` covers exactly the nodes after it. So the comparison gives the same answer as the full scan. A removed node can be forgotten, because a greater value after it is already counted.

The order also comes out right. Walking backwards meets the kept nodes last to first, and adding each at the front puts them first to last again.

Two near-misses:

- **Comparing with the next node only.** On `[3, 1, 5]` this keeps the 3, because its neighbour is 1. The 5 further along should remove it.
- **Dropping equal values.** On `[7, 7, 7]` every node stays, because equal is not greater. Test with `>=`, not `>`.

### Cost

Each node is handled twice: once to turn its link, once on the walk back. Each time takes constant work, so this is O(n) time. The nodes themselves are relinked, and only a few variables are kept, so it is O(1) extra space.
