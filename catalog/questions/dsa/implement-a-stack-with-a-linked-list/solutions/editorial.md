## Walk the list on every call

A stack gives back the newest value first. A linked list has two ends, so the hard part is choosing which end holds the newest value.

The natural start is to add each new value at the end of the list. The object keeps only `head`, the name for the first node. The last node is then the top of the stack.

The picture below runs the first example, one call per step. Watch the brace: it marks the nodes each call walks over.

<figure data-figure="walk-end"></figure>

The answers are right. But the only way to the last node is from `head`, one link at a time. So `push`, `top` and `pop` pass the whole stack, and `size` counts it node by node.

With `n` values on the stack, that is O(n) time for each of these calls. Pushing 50,000 values takes over a billion steps. The question asks for constant time, which means the same work however many values there are. The nodes take O(n) space.

## Keep the top one step away

One node never needs a walk: the first one, because `head` is already on it. So let the first node be the top.

- `push` makes a node that links to the old first node. Then `head` moves onto the new one.
- `pop` moves `head` along one link, to the next node.
- `top` reads the node `head` is on.
- `size` reads `count`, a number that goes up on a push and down on a pop.

The picture below runs the same calls. Watch where `head` goes at each push and pop.

<figure data-figure="one-step"></figure>

### Why it's correct

The links from `head` always pass the values from newest to oldest. A push puts the newest value in front and changes nothing behind it. A pop takes the newest away, and what is left is the list as it was before that value came. So the first node is always the top.

### An empty stack

With no node, `head` is on nothing. A pop must check for that and leave both `head` and `count` alone. The picture below runs the second example, which pops an empty stack.

<figure data-figure="empty-stack"></figure>

If the count went down anyway, `size` would answer -2 on `pop-an-empty-stack`, where 0 is right. Also ask whether there is a node, not whether the value is 0. A pushed 0 is a value like any other.

### Two near misses

The first keeps a second name, `tail`, for the last node. A push there needs no walk, and neither does a pop at `head`. Every call is fast, but the picture below shows what goes wrong on `trap-fifo`.

<figure data-figure="two-ends"></figure>

That is a queue: the oldest value leaves first. A stack must add and remove at the same end. That end can't be `tail`, because a pop there needs the node before it, and no link leads back.

The second keeps a copy of the last pushed value for `top` to return. Push 4, push 9, then pop. The copy still says 9, but the top is 4. The test `trap-stale-top` catches it. The node at `head` is always up to date, so read that.

### Cost

Each call changes or reads `head`, `count` and at most one node, so it takes O(1) time. The stack holds one node for each value, which is O(n) space.
