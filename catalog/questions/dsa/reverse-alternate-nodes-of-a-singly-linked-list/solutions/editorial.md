## Split into two chains

The even nodes are easy, because they keep their order. The odd nodes must come out backwards, and a singly linked list can't be walked backwards.

(Here "even" and "odd" always mean a node's index, never its value.)

### The simple ways

One way is to store every node in an array, where any order is easy to read off. Take the even indices going up, then the odd indices going down, and link each node to the next. That is O(n) time, but the array costs O(n) extra space.

Without an array, walk the list once and move each node into one of two chains. A chain is a linked list we build as we go. Even nodes go to one, odd nodes to the other, and at the end we link the second after the first.

The obvious place to add a node is the back of its chain. The picture below tries that on the fourth example. Watch the odd chain, and compare it with the list to return.

<figure data-figure="append"></figure>

The even chain is right. The odd chain holds the right nodes in the wrong order: 80, 20, 40 where the answer has 40, 20, 80. We could walk that chain again and reverse it. That works, but there is a shorter way.

### Add odd nodes at the front

A chain built at its back keeps the order you met the nodes in. A chain built at its front reverses it, because each new node lands before all the earlier ones. So add each odd node at the front, and the chain is reversed as it grows.

The picture below makes that one change. Watch where 20 and 40 go.

<figure data-figure="push-front"></figure>

Two pointers do the work. `even_tail` is on the last node of the even chain, where the next even node is added. `odd_head` is on the first node of the odd chain, where the next odd node is added.

### What happens to the links

No node is copied. Each pass rewrites one link, and the picture below shows which. Watch the lower row: its arrows turn to point left.

<figure data-figure="links"></figure>

An odd node's link is overwritten in its own pass, and that link was the only way to the rest of the list. So every pass first saves the next node as `nxt`. Skip that on `three-nodes`, which is 1, 2, 3, and the walk ends after 2. The 3 is lost.

The dummy is a spare node that stands before the even chain. With it, the first even node is added like any other, and an empty list needs no special case. The answer starts at the node after the dummy.

### Why it is correct

After every pass, the even chain holds the even nodes met so far in order, and the odd chain holds the odd ones in reverse. Each pass keeps both true, so they are true at the end. The first odd node was linked to nothing, so the final list ends there and never loops.

### The link that is easy to forget

After the loop, `even_tail.next = odd_head` joins the chains. Leave it out, and a list with an even count still comes out right. There, the last even node already points at the last node, which is `odd_head`, as 60 does in the picture above. With an odd count the last even node points at nothing, and the odd nodes vanish. On the first example, 3, 8, 5, 2, 6, that returns only 3, 5, 6.

### Cost

Each node is visited once, with a fixed amount of work: O(n) time. Only a dummy and a few pointers are kept: O(1) extra space. Adding at the front to reverse a list is often called head insertion.
