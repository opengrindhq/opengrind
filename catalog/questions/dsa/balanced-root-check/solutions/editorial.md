## Climb from every node

The question is about two branches, but the list shows no branches. It only holds values and `-1` marks, so we first have to find out who hangs under whom.

The list gives that away in order. Each node owns two entries, and the pairs come in the order the nodes appear. So we keep a list `order` of the nodes found so far. Each node in turn takes the next two entries, and we write down the `parent` of every child it finds.

Now measure routes from below. From each node, climb to its parent, then to that one's parent, until the root is next. The nodes counted on the way make one route. The climb ends at the root's left or right child, which tells us the side. Each side keeps its longest route.

The picture below climbs from every node of the fourth example. Watch the last climb, from 6: both nodes above it were already used.

<figure data-figure="climb"></figure>

It is correct, since the deepest node on each side gets its turn. But climbs near the bottom repeat the climbs above them. In a single line of 49,999 nodes, they count about 1.25 billion nodes in total. That is O(n²) time.

## Count layers on each side

We don't need a route for every node. We need to know how many layers each side has. The longest route down takes one node from each layer, so the two numbers are the same.

To move down a layer we need children, not parents. So the first pass writes the `left` and `right` child of each node. The picture below shows it. Watch the orange nodes: they wait in line, and the one found first is handled first. Such a line is called a queue.

<figure data-figure="link"></figure>

Now start at the root's left child, which is layer 1 of the left side. Collect the children of that layer, and they are layer 2. Go on until a layer has no children. Then do the same from the root's right child.

<figure data-figure="count"></figure>

The left side has 2 layers and the right side has 3, so the answer is `false`. Going through a tree one layer at a time is called breadth-first search.

### Why it is correct

Every node below the top of a side is the child of a node one layer up. So collecting all the children of a layer gives the whole next layer. The count stops only when nothing is left below, so it is the depth of that side. An empty side has no first layer, so its count stays 0.

Only these two counts are compared. A common slip is to ask every node for matching sides, which is a stricter question. The picture below runs that slip on the test `root-only-trap`.

<figure data-figure="every-node"></figure>

Another slip is to look for the children of entry `j` at entries `2j + 1` and `2j + 2`. That only works while no child is missing, because a `-1` has no entries of its own. In the fourth example, 9 sits at entry 4. The slip would take 6 as its child, but 6 belongs to 2. On the test `matching-chains` it gives the wrong answer.

A function that calls itself can find the depths too. On a line of 49,999 nodes, though, it has that many calls open at once. That overflows the call stack in many languages, and the loop here avoids it.

### Cost

Linking reads each entry once. Counting visits each node below the root once. So this is O(n) time. The child lists and the order of the nodes take O(n) space.
