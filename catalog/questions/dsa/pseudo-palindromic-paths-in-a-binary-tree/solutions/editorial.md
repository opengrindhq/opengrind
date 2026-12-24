## Copy each path and check it at the leaf

Trying every order of a path's digits is hopeless: ten digits can already have hundreds of thousands of orders. So first find out what makes a path good.

A palindrome is mirrored around its middle. Every digit has a partner on the other side, except perhaps one in the middle. So a path is good when at most one digit appears an odd number of times.

The simplest way uses that rule directly. Walk down from the root, and copy the path at every node with the node's own digit added. At a leaf, count each digit in the copy.

The picture below does this on the fourth example. Watch the first column: the root's digit is written again at every node.

<figure data-figure="copy-paths"></figure>

It is correct, because every leaf checks its own whole path. But a deep node copies a long path. With `n` nodes, that is O(n × depth) time. A chain of 100,000 nodes would copy about 5 billion digits. The waiting copies can take O(depth²) space.

## Carry one bit for each digit

The check at a leaf never uses the order of the digits, nor how many there are. It only asks which digits have an odd count. That is nine yes-or-no answers, however long the path is.

So keep one bit for each digit: 1 when its count so far is odd, 0 when it is even. Bit `d` stands for digit `d`, and all the bits together are one number, called a bit mask. No node holds 0, so bit 0 stays unused. Passing a node with digit `d` turns odd into even or even into odd, so it flips that bit. The code is `above ^ (1 << digit)`, where `^` is XOR.

The picture below runs this on the same tree. Each node makes its own mask from the one its parent handed down, so branches never mix. A stack holds the nodes still waiting. Watch the right child 2: its mask is already 0, but it has a child, so no path ends there.

<figure data-figure="carry"></figure>

Following one branch to its end before the next is depth-first search.

### At most one 1

At a leaf, the path is good when the mask has at most one 1. There is a short test for that. Subtract 1, and the lowest 1 becomes 0. The bits above it stay the same. So `odd & (odd - 1)` is the mask without its lowest 1. If nothing is left, there was at most one. A mask of 0 has nothing to lose and stays 0. The picture below tests the three leaves.

<figure data-figure="leaf-test"></figure>

### Why it's correct

Every node flips exactly one bit of the mask it was handed. So a leaf's mask says exactly which digits have an odd count on its path. With at most one of those, we can put it in the middle and split the pairs around it. With two or more, only one fits in the middle and another has no partner.

Three slips break this:

- **Allowing only even counts.** On `digit-extremes`, each of the three paths has one digit with an odd count. The answer is 3, and this gives 0.
- **Allowing only a single 1.** A mask of 0 is good too. On `example-3`, the path 6, 6 has a mask of 0, and it counts.
- **Checking before the leaf's own flip.** On `leaf-trap`, a root of 2 with a leaf of 1, the mask handed down has a single 1. The full path 2, 1 has two, so the answer is 0.

### Cost

Each node is taken off the stack once, with constant work. That is O(n) time.

The stack holds at most one waiting node for each level, plus the one coming next. Each carries one number, so it is O(depth) space. Because the stack is our own, a chain of 100,000 nodes can't run out of recursion.
