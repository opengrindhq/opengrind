## Look back for each parent

Making the nodes is easy: one for each opening bracket, numbered as we go. The hard part is the parent. Nothing in the string names it.

But its position gives it away. A pair sits directly inside the nearest pair that is still open around it. So stand on an opening bracket and look back. A closing bracket on the way means a whole pair to skip. The first opening bracket that isn't part of a skipped pair is still open, and its node is the parent.

The picture below does this on the third example. Watch the grey brackets, the closed pairs it has to skip.

<figure data-figure="look-back"></figure>

This is correct, but later siblings read the same closed pairs again. Take a root with 9,999 leaves. The last leaf looks back past all the others, and the leaves together read about 100 million brackets.

That is O(n²) time in the worst case, for a string of length `n`. The nodes and their positions take O(n) space.

## Build with a stack of open nodes

Looking back only ever searches for the nearest node that is still open. So don't search for it: keep the open nodes as you read.

Each bracket changes that list in one way, always at its end:

- `(` makes a node. The last open node is its parent. Then the new node joins the end of the list.
- `)` closes the last open node, so it leaves the list. Its parent is last again.

A list that only changes at one end is a stack. The picture below reads the same string once. Watch the row of open nodes: its last node is always the next parent.

<figure data-figure="open-nodes"></figure>

Node 4 closes, then node 3. That puts node 1 back at the end, just in time for node 5. The looking back is gone.

### Why it's correct

In a balanced string, a closing bracket always matches the latest bracket still open. So removing the last node removes the right one. The nodes left are exactly the pairs around the current position, outermost first. The last of them is the pair directly around the next bracket, which is what a parent is.

Children come out in order too, because the string is read from left to right.

### The mistake to avoid

It is tempting to remember only the last node opened. That works while the brackets keep going deeper. The picture below runs it on `(()()())`, where the root should have three leaves.

<figure data-figure="never-up"></figure>

A closing bracket is not empty news. It says to go back up to the parent.

### Cost

Each bracket is read once. It adds or removes one node at the end of the stack, which is constant work. That is O(n) time.

The tree has `n / 2` nodes, and the stack holds at most one node for each level of the tree. Together that is O(n) space.

A recursive version has the same cost, but makes one call inside another for each level. A string of 10,000 nested pairs can use up the call stack. Our own stack has no such limit.
