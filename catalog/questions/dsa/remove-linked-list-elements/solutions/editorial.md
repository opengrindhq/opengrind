## Remove from the rest of the list, then check the head

Removing a node means changing the link of the node before it. In a singly linked list, no node knows which one that is.

Recursion gets around this by working from the end. Call the same function on the rest of the list, starting after `head`, and get it back clean. Link `head` to that answer. Then decide about `head` alone:

- **It holds `val`:** return the rest, and leave this node out.
- **It holds anything else:** return `head`, with the clean rest behind it.

The picture below starts when every call is waiting for the one after it. Watch the brace shrink as the answers come back from the end.

<figure data-figure="from-the-end"></figure>

It is correct, because each call gets a clean rest and makes one right decision about its own node. An empty list is already clean, so the calls have somewhere to stop.

Each node is handled once, which is O(n) time. But every node has a call waiting, and each waiting call takes memory. That is O(n) space on the call stack. On 10,000 nodes it can fail where the default stack is small, as it is in Python.

## Walk with a placeholder node in front

We can do it in one walk, with no calls waiting. Keep a pointer `cur` on a node that stays, and always check the node after it. If that node has to go, `cur` is already on the node whose link must change.

One node breaks this plan: the first, which has no node before it. So put an extra node in front of the list, usually called a dummy node, and start `cur` there. Now every node of the list has one before it.

At each step, look at `cur.next`:

- **It holds `val`:** link `cur` past it, and leave `cur` where it is.
- **It holds anything else:** move `cur` onto it.

Watch when `cur` moves in the picture below. It only ever moves onto a node that turns green.

<figure data-figure="walk"></figure>

At the end, return `dummy.next`, not `head`. Here `head` is still the first 5, which is out of the list. If every node was removed, `dummy.next` is nothing, and that is the empty list we want.

### The trap: moving after a removal

After a removal, `cur` has a new next node that nobody has checked. If `cur` steps onto it, that check never happens. The picture below makes this mistake on `1, 2, 2, 3` with `val = 2`.

<figure data-figure="moved-on"></figure>

It returns `1, 2, 3`, but the answer is `1, 3`. The correct walk stays on 1 and removes both 2s, one after the other.

### Why it is correct

Every node from the first up to `cur` has been checked, and only nodes that stay are still linked there. Each step either removes the next node or adds it to that checked part. When `cur` has no next node, the checked part is the whole list.

### Cost

Each step settles one node, so the walk takes O(n) time. It changes links in the list we were given and keeps only `dummy` and `cur`, so the extra space is O(1).
