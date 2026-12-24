## Link each depth as a list

A node can reach its children, but not the node beside it. The next node on the same depth may sit far away. It can have a different parent, with childless parents in between. So we need a way to see a whole depth in order.

The simplest way is to write each depth down. Keep a list of the nodes on one depth, from left to right. Link each node to the one after it. Then replace the list with their children, leaving out the missing ones. This is a breadth-first search, a walk that finishes one depth before starting the next.

The picture below runs this on the third example. Watch the third depth: four nodes have only two children between them, and those two end up side by side in the list.

<figure data-figure="level-lists"></figure>

Every node joins the list once, so this takes O(n) time. But the list holds a whole depth at once, and a wide depth can hold about half of the tree. That is O(n) extra space, and the task allows only constant space.

## Walk each depth, linking children as they come

Once a depth is linked, its `next` pointers already are the list. Follow them, and you visit that depth from left to right without storing it. The children you meet on the way also come out from left to right. So link each child to the next one you meet.

Two variables are enough to build the depth below:

- `first` is the first child found. The next depth starts there.
- `prev` is the last child found. When another child turns up, `prev` links to it, and that child becomes `prev`.

A missing child is skipped, so gaps need no special case. When the walk ends, go down to `first`, clear both variables, and repeat. The top depth is one node, so it starts out linked.

In the picture below, green is the node being visited and orange is `prev`. Watch 3 stay orange while the walk passes node 6, which has no children. Then 3 links to 8.

<figure data-figure="walk-children"></figure>

### Why nothing is missed

The walk visits every parent on a depth, in order, and takes its left child before its right. So the children come out in exactly their order on the depth below. If two children come out one after the other, no node lies between them.

Every link we follow is ready in time, because a whole depth is linked before we go down to it.

### The traps

Three shortcuts work on many trees and then fail:

- **Linking only children of the same parent.** In `cousins`, 6 must link to 14, and they have different parents.
- **Looking only at the very next parent.** In the third example, 3 must link to 8. The next parent, 6, has no children, so the search has to go past it.
- **Starting the next depth under the leftmost parent.** In the third example, node 9 is leftmost and has no children. A walk that looks only there stops, and 5 never links to 10.

### Cost

Each node is visited once and linked at most once, so this takes O(n) time. The walk keeps four variables: `start`, `node`, `first` and `prev`. The links it follows are part of the answer, so the extra space is O(1).
