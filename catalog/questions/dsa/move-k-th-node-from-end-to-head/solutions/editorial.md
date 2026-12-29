## Count the length, then walk again

The node is counted from the end, but the links only go forward. Once you reach the last node, you can't step back.

If we knew the length, we could count from the start instead. The node to move and everything after it make `k` nodes. So `length - k` nodes stand in front of it.

Moving a node also needs the node before it, because that node's link has to change. That is the last of the `length - k` nodes in front. If that number is 0, the node is already first: return `head`.

The picture below walks the fourth example. It counts the list first, then starts again and stops on the node before the one to move.

<figure data-figure="count"></figure>

Two link changes then put the node in front. They are the same in both approaches, and a picture further down shows them.

The time is O(n) and the space is O(1). The price is a second walk from the start. An interviewer will often ask for one walk.

## Lead ahead, then trail

The length was only a way to find out how far we are from the end. A second marker can tell us that directly.

Stand on the node that is `k` from the end and follow the links. After `k` of them you are past the last node. So send one marker, `lead`, `k` links ahead of another, `trail`. Then move both together. When `lead` runs off the end, `trail` is on the node to move.

A third variable, `prev`, remembers the node `trail` just left. We need it for the link change.

In the picture below, watch the bracket between the markers. It grows to 4 links, then slides without changing size. When its front touches the end, its back is on 90.

<figure data-figure="walk"></figure>

Moving two markers a fixed gap apart is a form of two pointers.

### Moving the node

Two links change. `prev` skips the node, and the node points at the old head. Then the node is the new head.

<figure data-figure="relink"></figure>

The order matters. Only the moved node knows what comes after it, so read that link before you overwrite it. The other way round, `prev` is pointed at the old head and the list turns into a loop. On `[1, 2, 3, 4, 5]` with `k = 2`, reading the result gives 4, 1, 2, 3, 1, 2, 3 and never ends.

### Why it is correct

`trail` and `lead` move one link at a time, so the gap stays `k`. The walk stops when `lead` is just past the last node. At that moment `trail` is `k` links before the end, which is node `k` from the end.

The gap has to be `k`, not `k - 1`. One link short, and `trail` stops a node too late. On `[1, 2, 3, 4]` with `k = 2`, that moves 4 instead of 3.

### When the node is already first

When `k` is the length of the list, `lead` runs off the end as soon as the gap is open. `trail` never moves, and `prev` is still empty.

<figure data-figure="first-node"></figure>

So an empty `prev` means there is nothing to do: return `head`. Without that check, the code tries to change the link of a node that doesn't exist, and crashes. The list `[5, 4, 3, 2, 1]` with `k = 5` catches it.

### Cost

`lead` visits each node once and `trail` follows behind it, so the time is O(n). Only three variables are kept, so the space is O(1).
