## Walk from the start

The data can start anywhere, not only at the root. From a node in the middle it can go up as well as down, and each choice opens a whole side of the tree.

So stop thinking of the root as the top. The parent is a neighbour like any child. Pick the tree up by the start instead, and everything hangs below it, the old parent too. The picture below does this to the fourth example, which starts at the node with value 4.

<figure data-figure="picked-up"></figure>

Each neighbour of the start now leads to its own side of the tree. The data finishes one side before it enters the next, smallest neighbour first. The same rule holds again inside each side. So the order is 4, then the side of 2, then the side of 6, then the side of 8.

### Keep the waiting neighbours on a stack

First, list every node's neighbours, parent and children together, and sort each list by value.

At each node we enter one neighbour now, and the others wait. They must wait until that whole side is finished, however big it is. So the node we need next is always the one that started waiting last. A stack gives back the last thing put on it, so it fits.

Put the start on the stack, then repeat. Take the top node and add its value to the order. Push its neighbours from largest to smallest, so that the smallest ends on top. Leave out the one that passed it the data.

Watch 9 in the picture below. It is bigger than 6 and 8, which are both waiting, and it still comes before them.

<figure data-figure="walk"></figure>

This is depth-first search with an explicit stack.

### Read the answers

The finished order holds the answer for every `k` from that start: place `k` is index `k - 1`. So walk once for each start, save the order, and only read it when the start comes back.

<figure data-figure="read-off"></figure>

### Why it is correct

When we take a node, its other neighbours go on top of everything that was waiting. So the whole of its side leaves the stack before anything below it does. That is the rule in the question. The smallest neighbour is on top, so the sides come out in the right order.

No node is reached twice. A tree has only one path between two nodes, so the only neighbour that already has the data is the one it came from. Leaving that one out is enough, with no list of visited nodes.

### Two ways to get it wrong

**Walking only into children.** It works from the root, but from anywhere else it never reaches the parent's side. The picture below shows the second example, which starts at the bottom of the tree.

<figure data-figure="only-down"></figure>

**Always taking the smallest value that is waiting, anywhere.** The choice is only between neighbours of the current node. In the fourth example this takes 6 straight after 2, but 9 comes next, because it is on the side of 2.

### Cost

Building the lists takes O(n), and sorting them takes O(n log n) in total. One walk pushes and takes each node once, so it is O(n). There are at most `n` different starts, so all the walks together take O(n²) time. For 1,000 nodes that is about a million steps. Each saved order holds `n` values, so the space is also O(n²).

Without the saved orders, each query walks again. That is O(n) for each query, even when the start repeats.
