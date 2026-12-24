## Copy the values into an array and swap there

One node is counted from the start, which is easy to reach. The other is counted from the end, and the links only go forward. Once you stand on the last node, you can't step back.

An array has no such problem. Walk the list once and copy every value into an array. With `n` values, node `k` from the start is at index `k - 1`. Node `k` from the end is at index `n - k`. Swap the values there, then write the array back into the nodes.

The picture below walks the first example. The list only changes at the end, when the array is written back.

<figure data-figure="copy"></figure>

This takes O(n) time. It also takes O(n) space, because it copies every value to move two of them.

We could skip the array: walk once to count `n`, then walk again `n - k` steps from the head. That needs O(1) space, but it starts from the front a second time.

## Two markers, a fixed gap apart

The length was only a way to learn how far we are from the end. A second marker can show that directly.

Node `k` from the end is always `k - 1` links before the last node. So keep two markers `k - 1` links apart. When the front one is on the last node, the back one is on the node we want.

That gap costs nothing extra. Reaching node `k` from the start takes `k - 1` links from the head, the very distance we need. So leave `first` on that node, start `scout` there too, and start `second` on the head.

The picture below runs this on the first example, with `k = 2`. Watch the bracket: it slides along the list and stays 1 link wide.

<figure data-figure="walk"></figure>

Moving two markers a fixed gap apart is a form of two pointers.

### Why it is correct

`scout` and `second` move one link at a time, together, so the gap never changes. `scout` stops on the last node, and `second` is `k - 1` links before it. That is node `k` from the end.

The stop matters. If `scout` runs on until it is empty, `second` goes one node too far. On `[10, 20, 30, 40, 50, 60]` with `k = 2`, that swaps 20 with 60 instead of 50.

### When k is past the middle

Then `second` ends up before `first` in the list. The code needs no extra case, because a swap works the same in either order. The picture below shows this on the fourth example, where `k` is 5 and the list has 7 nodes.

<figure data-figure="far-k"></figure>

When the list has an odd number of nodes and `k` is the middle one, both markers end on the same node. Swapping a value with itself changes nothing, so this needs no extra case either.

### Cost

`first` takes `k - 1` links and `scout` takes the other `n - k`, so together they cross the list once. `second` follows behind with `n - k` links of its own. The time is O(n). Only three markers and the gap are stored, so the space is O(1).
