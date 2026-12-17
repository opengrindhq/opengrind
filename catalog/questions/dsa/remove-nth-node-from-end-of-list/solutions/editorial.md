## Remember every node, then go back

The node is counted from the end, but the links only go forward. Once you are at the last node, you can't step back to it.

There is a second catch. To remove a node, you change the link of the node before it. The first node has no node before it. So put a placeholder in front of the head, called a dummy node. Now every node has one before it, even the first.

The simplest plan is to store every node during one walk. A stored list can be read from its back. The node to remove is `n` from the end, so the node before it is `n + 1` from the end.

The picture below walks the first example. Watch the store fill up, then the count back from its end.

<figure data-figure="store"></figure>

This takes O(n) time. It also takes O(n) space, because it keeps a reference to every node when it needs only one of them.

## Count the length, then walk to the spot

We can do without the store if we know the length. With `length` nodes in the list, `length - n` of them stand in front of the one to remove. So that many steps from the dummy node lead to the node just before it.

The picture below counts first, then starts again from the dummy node.

<figure data-figure="count"></figure>

The time is O(n) and the space is O(1). The price is a second walk from the front. An interviewer will often ask for one walk.

## Two markers, one walk

The length was only a way to find out how far we are from the end. A second marker can tell us that directly.

The node before the one to remove is always `n + 1` links from the end, counting the link out of the last node. So send one marker, `lead`, that many links ahead of another, `lag`. Then move both together. When `lead` reaches the end, `lag` is on the node we want.

In the picture below, watch the bracket between the markers. It grows to 4 links, then slides along the list without changing size. When its front touches the end, its back is on 2, just before the 7.

<figure data-figure="walk"></figure>

Moving two markers a fixed gap apart is a form of two pointers.

### Why it is correct

Both markers move one link at a time, so the gap never changes. `lead` stops just past the last node. `lag` is `n + 1` links behind, so the node after `lag` is `n` from the end.

The gap has to be `n + 1`, not `n`. With a gap of `n`, `lag` stops on the node to remove, and the code unlinks the one after it. On `[10, 20, 30, 40, 50]` with `n = 3`, that removes 40 instead of 30.

### When the first node goes

When `n` is the length of the list, `lead` reaches the end as soon as the gap is open. `lag` never leaves the dummy node, and that is the right place to be. The picture below shows this on the second example.

<figure data-figure="first-node"></figure>

Return the node after the dummy, not `head`. `head` still names the removed node. Without a dummy node, this case needs code of its own, and forgetting it is the usual mistake. The list `[9, 1, 2, 3]` with `n = 4` catches it.

### Cost

`lead` visits each node once and `lag` follows behind it, so the time is O(n). Only the two markers and the dummy node are extra, so the space is O(1).
