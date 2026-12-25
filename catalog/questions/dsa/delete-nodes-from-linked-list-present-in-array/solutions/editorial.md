## Keep a set of values and relink around removed nodes

Two things make this harder than it looks. Each node needs a quick answer to "is this value in `nums`?" And removing a node means changing the node before it, which the first node doesn't have.

### The plain way

For each node, search `nums` from the start. A value that isn't there is compared with all of `nums`. With `n` nodes and `m` values, that is O(n × m) time. At the limits, 100,000 nodes and 100,000 values, it can reach 10 billion comparisons.

Most of that work is reading the same values again.

### Look up instead of searching

So read `nums` once, and put its values in a hash set called `banned`. A hash set can say whether it holds a value without looking through the others. Each node now needs one lookup. A value that repeats in `nums` is simply stored once.

### Relink from the last kept node

To remove a node, link the node before it to the node after it. The node before it must be one we kept, so we remember the last kept node as `tail`. (It is the tail of the list we have built so far, not of the whole list.)

The first node has no node before it. So put an extra node in front, usually called a dummy node, and start `tail` there. It isn't part of the answer and is never checked. Now the head is removed like any other node.

At each node, there are two cases:

- **Its value is in `banned`:** link `tail` past it. `tail` stays where it is.
- **It isn't:** the node stays, and `tail` moves onto it.

The picture below runs this on `4, 6, 1, 4, 6, 2` with `nums = [4, 6]`. Watch `tail`: it moves only when a node turns green.

<figure data-figure="walk"></figure>

At the end, return `dummy.next`, not `head`. Here `head` is still the first 4, which was removed. If no node is kept, `dummy.next` is nothing, which is the empty list we want.

### The trap: jumping over the next node

After a removal, the next node may have to go too. It is tempting to jump over it, because the link has just been fixed. The picture below makes that mistake on the same list.

<figure data-figure="skipped-node"></figure>

It returns `6, 1, 6, 2`, but the answer is `1, 2`. The same slip can also lose a good node: on the first example only 7 is left. The second and third removals link `tail` past the 1 and then the 2, which nobody checked. After every check, `node` must move on by exactly one.

A second slip is to start at the head and only check the nodes after it. With `nums = [1]` and the list `1, 2`, the 1 is never checked and stays.

### Why it is correct

`node` visits every node once, so none is missed. After each check, the list from `dummy` to `tail` holds exactly the checked nodes that stay, in their order. The link after `tail` leads to the first node not yet checked. When no node is left, that link is nothing, and the kept nodes are the whole list.

### Cost

Building the set takes O(m) time. The walk does one lookup per node, O(1) on average. The total is O(n + m) time. The set holds at most `m` values, so the extra space is O(m). Relinking reuses the nodes we were given and adds only `dummy`.
