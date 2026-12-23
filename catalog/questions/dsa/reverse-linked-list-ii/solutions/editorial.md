## Collect, reverse the slice, rebuild

Only the middle of the list turns around, and both of its ends must stay joined to the rest. In a linked list you can't jump to a position or walk backwards, so even finding the last node of the range takes a walk.

Copy the values into an array, and the range becomes a slice. Reverse that slice, then build a new list from the array.

The picture below does this on the fourth example. Watch what gets built on the way to a small change.

<figure data-figure="copy"></figure>

It is correct, because the array keeps list order and only the slice changes. The usual slip is counting: position `left` is index `left - 1`.

Copying and rebuilding each take one walk, so this is O(n) time. The array and the second list take O(n) space. Yet the list already holds every node we need. We only have to change some links.

## Splice each node to the front of the range

Take the range one node at a time. Lift out its second node and put it at the front. Then do the same with the third, and so on. Each lifted node lands in front of all the earlier ones, so the range ends up in reverse order.

Two nodes matter:

- `before` is the node just ahead of the range. Every lifted node goes right after it.
- `current` is the range's first node. It is never lifted, and it ends up last in the range.

If the range starts at the head, no node is ahead of it. So put a placeholder, often called a dummy node, in front of the head. Now `before` always exists.

The picture below walks the fourth example. Watch `current`: it stays on the same node, and that node slides back one place at each lift.

<figure data-figure="lifts"></figure>

A range of `right - left + 1` nodes needs `right - left` lifts, because `current` isn't lifted.

### One lift is three links

Call the node after `current` `following`. Then write three links, in this order:

1. `current` leads to the node after `following`.
2. `following` leads to the front of the range, which is `before.next`.
3. `before` leads to `following`.

The second link is the easy one to get wrong. After the first lift, the front of the range is no longer `current`, so linking `following` to `current` would lose the nodes already lifted.

The picture below writes the links one at a time. The nodes stay put, and `current` is the one drawn at the bottom. In the row under them, watch the lifted node drop out and come back at the front.

<figure data-figure="links"></figure>

### Why it is correct

After every lift, the range reads: the lifted nodes in reverse order, then `current`, then the nodes not lifted yet. The next lift takes the first of those and puts it in front, so this stays true. When none is left, the whole range is reversed.

Both ends stay joined. `before` always leads to the front of the range. `current` always leads to whatever comes after it, which at the end is the node after the range.

If `left` equals `right`, there are no lifts and nothing changes. One lift too few leaves the last node of the range in its old place. On `head = [1, 2, 3]` with the whole list as the range, that gives 2, 1, 3 instead of 3, 2, 1.

### Return the node after the placeholder

When `left` is 1, `head` is `current`, so it ends up last in the range. Returning it is the common slip. On `head = [4, 5, 6]` with `left = 1` and `right = 2`, that gives 4, 6 and loses the 5.

The picture below runs the first example, where the range is the whole list. Compare what `head` leads to with what the placeholder leads to.

<figure data-figure="old-head"></figure>

### Cost

The walk to `before` and the lifts together take at most `right` steps, each with constant work. So this is O(n) time, in one pass. It keeps a placeholder and a few names, so it is O(1) space.
