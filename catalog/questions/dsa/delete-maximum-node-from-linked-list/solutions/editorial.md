## Find the largest value, then walk again

Two things make this harder than it looks. The largest value could be anywhere, even in the last node. And to take a node out, you change the link that leads into it. That link belongs to the node before, and a singly linked list has no way to step back.

The simplest answer walks the list twice. The first walk looks at every node and keeps the largest value. The second walk starts again from the head and looks for that value.

Let `prev` be the node the second walk is on. Look at the node after `prev`, not at `prev` itself. When that next node holds the largest value, `prev` is the node whose link must change. Link it past the next node.

The picture below runs the fourth example. Watch where `prev` stops.

<figure data-figure="two-walks"></figure>

The second walk goes from the head and stops at its first match. So on a tie it deletes the node closest to the head, as asked. The head has no node before it, so check it first: if it holds the largest value, return the node after it.

This takes O(n) time, for at most two walks, and O(1) space. An interviewer will often ask you to do it in one.

## Single pass with the predecessor

The second walk only finds the node before the largest one. But the first walk was already there: it stood on that node just one step earlier. So save it at that moment.

Walk with `cur`, and keep `prev` on the node just before it. Two more variables remember what matters:

- `best` is the node with the largest value so far.
- `best_prev` is the node just before `best`.

When `cur` is larger than `best`, move both: `best` takes `cur`, and `best_prev` takes `prev`. When it isn't, leave both alone. At the end, link `best_prev` past `best`.

In the picture below, each node after the first rules out one more. Watch `best_prev`: it stays where it is while `prev` walks on.

<figure data-figure="one-walk"></figure>

### Why it is correct

After each step, `best` is the first node that holds the largest value seen so far. A smaller node can't be the answer. An equal node comes later, so it is further from the head, and it loses the tie. When the walk ends, every node has been checked, so `best` is the node to delete.

Two slips are easy to make:

- **Using `>=` in place of `>`.** Then an equal node replaces `best`, and the last of the tied nodes goes. On `[3, 5, 1, 5, 2]` that deletes the second 5 instead of the first.
- **Moving `best_prev` at every node.** Unless `best` is the last node, it ends up past the right place, so changing its link doesn't take `best` out. On `[-4, -1, -7]` nothing is deleted at all.

### When the head is the largest

`best` starts on the head, and `best_prev` starts empty. If no node is larger, `best` never moves, so `best_prev` is still empty at the end. No link leads into the head, so there is none to change. Return `head.next`.

On `[10, 3, 8, 1]` that gives `[3, 8, 1]`. A list of one node works the same way: its `head.next` is the empty list. Code that skips this check fails here, because it tries to change a link on a node that doesn't exist.

### Cost

Each node is checked once, with a fixed amount of work, so the time is O(n). It can't be less: any node we skip could hold the largest value. We keep four variables, so the space is O(1).
