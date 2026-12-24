## Keep the values in an array

Each call is easy to state. The hard part is that values can go in or come out anywhere, and the list must stay in order.

The simplest way keeps the values side by side in an array. Check the position first, then insert, delete or read. The picture below runs the calls of the fourth example. Watch which values move.

<figure data-figure="shift"></figure>

The answers are right, and reading by position takes O(1) time. But an insert or a delete moves every value after it, so it takes O(n) time for `n` values. At the front, that is all of them. It also isn't what the statement asks for: a list built from nodes.

## Link the nodes, and walk to the end

In a list of nodes, each value sits in its own node, with a link to the next one. The order lives in the links. So an insert changes a link or two, and no value moves.

The price is finding the place. There are no positions to jump to, only links to follow from the front. The picture below runs the same calls with nodes. The first node, `head`, is a placeholder: it holds no value of the list. The next part says why it is there.

<figure data-figure="walk-end"></figure>

Adding at the front is now O(1). But look at the calls that add at the end. Each walks over the whole list to find the last node, which is O(n) time.

## Placeholder, tail and count

Two small additions fix this: the placeholder in front, and a name for the last node.

Start with the insert. The link that must change is the one leading into the position, and it belongs to the node before. So stop one node early, on `prev`. The first value has no node before it, and that is what the placeholder is for. It is often called a dummy node.

The picture below shows the two inserts and the delete, one move at a time. Watch where `prev` stops, and which link is made first.

<figure data-figure="relink"></figure>

The order of the two links matters. The new node takes its own link first, while `prev` still leads to the rest of the list. Change `prev` first and the rest is lost. The test `middle-insert-delete` catches that.

Now the end. Keep `tail`, the last node, so adding there changes one link and needs no walk. Keep `size` too, the number of values. It says whether a position is valid before any walk begins.

<figure data-figure="every-call"></figure>

### Why it's correct

After every call, three things hold. The links from `head` pass every value in order. `tail` is the last node, or the placeholder when the list is empty. `size` is the number of values. Each call checks its position against `size`, so a walk never runs off the end.

An insert at the length is an add at the end, so it uses the same code and moves `tail`. The case people miss is deleting the last value: `tail` must move back to `prev`.

Forget it, and `tail` still names a node that is out of the list. On `1 → 2`, delete position 1 and then add 3 at the end. The 3 is linked after the removed 2, so no link from `head` leads to it. But `size` went up to 2, so `get(1)` walks off the end of the list and the code fails. The answer should be 3.

The two bounds differ by one. An insert may use a position equal to `size`, but a read or a delete may not.

### Cost

Adding at either end is O(1). A read, insert or delete at position `index` walks there, so it takes O(index) time. The exception is an insert at the length, which goes straight to `tail`. The nodes take O(n) space.
