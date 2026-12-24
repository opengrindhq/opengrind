## Overlay the two trees spot by spot

The two trees can have different shapes. At any spot, both trees may have a node, only one may, or neither. The code must handle all of these without following a child that isn't there.

A first idea is to list the values of each tree and add the lists. That fails, because equal positions in two lists need not be the same spot in the trees. So we walk both trees together, taking the same turns in each.

Start at the two roots. If both exist, the merged root holds their sum. What is left? The two left sides have to be merged, and so do the two right sides. Each is the same question on smaller trees, so the function can call itself. This is recursion.

When a side is empty there is nothing to add, at this spot or anywhere below it. So the other tree's part is already the answer, and we return it whole. If both sides are empty, that same rule returns nothing.

The picture below runs this on the fourth example. Watch the 2 on the left. It arrives in the merged tree together with the 7 under it, and no call ever looks at the 7.

<figure data-figure="overlay"></figure>

### Why it's correct

Each call settles one spot, then hands its two sides to two more calls. The left call gets the two left children and the right call the two right children, so the pair always sits on the same spot. A call stops only where at least one tree has nothing left. There, the other tree's part needs no change.

### The empty side

The usual slip is to return the first tree whenever either side is empty. The picture below runs that on the test `disjoint-branches`: `root1 = [1, 2]` and `root2 = [3, null, 4]`.

<figure data-figure="lost-side"></figure>

Return the side that isn't empty. Checking `root1` first and returning `root2`, then checking `root2` and returning `root1`, covers every case.

Another slip is to merge the left sides but keep only one tree's right child. On `skewed-right` that gives 5, 2, 3 down the right side, where the answer is 5, 7, 9.

### Cost

Say the trees have `n1` and `n2` nodes. Only a spot with a node in both trees makes more calls, two each. There are at most `min(n1, n2)` such spots, so the time is O(min(n1, n2)).

Each of those spots also makes one new node. Calls wait inside each other, one for each level where both trees have a node, plus the last one. So the space is O(min(n1, n2)) too.

The parts kept whole are the input's own nodes, not copies. So the merged tree shares nodes with both inputs. Say so in an interview: changing the merged tree later could change an input.
