## Collect every word, then take the smallest

Each word starts at a leaf and ends at the root. But the nodes only link downwards, so we meet the root's letter first and the leaf's letter last. Every path reaches us backwards.

So carry the path down. Each node adds its letter to the end of its parent's path and hands a copy to each child. At a leaf, turn the path round: that is the leaf's word. Keep all the words, and return the smallest at the end.

The picture below runs this on the fourth example. The nodes still to visit wait on a stack, a pile where the newest is taken first. Watch the arrow at each leaf.

<figure data-figure="collect"></figure>

This is correct, because every leaf is reached once and no word is skipped.

### Cost

Let `n` be the number of nodes and `h` the number of nodes on the longest path. Each node copies a path of up to `h` letters, so this is O(n × h) time. The words take O(leaves × h) space, and they are all held until the end. In the test `caterpillar-large`, 8,500 nodes spell about 9 million letters.

## Walk once, keep the best word

We want one word, so why hold them all? One shortcut is to let each node hand up only the smaller of the words from its children. The picture below shows it going wrong. Watch the node `b` just below the root.

<figure data-figure="one-per-node"></figure>

The words `a` and `ab` agree until the shorter one ends. So `a` is smaller for now, but both words still have letters to come. Once `be` is added, they are `abe` and `abbe`, and `abbe` is the smaller.

So compare only finished words. A word is finished when we can read it from a leaf all the way to the root. Two finished words never change, so the larger one can be dropped for good. One best word is enough.

The paths can share space too. Keep one row of letters, with one place for each depth. A node writes its letter at its own depth, over whatever was there. At a leaf, read the row from that depth back to 0.

<figure data-figure="keep-best"></figure>

Going down one branch as far as it goes before trying the next is called depth-first search.

### Why it's correct

We finish everything below a node before leaving it. So while we are below a node, nothing else writes at its depth. That means places 0 to `depth` always hold the path to the current node. Every leaf is read once, and its word is compared with the best so far.

A long path can leave letters behind it, as in the last step above. They sit deeper than the current node. Start reading at `depth`, never at the end of the row.

Compare by dictionary order, not by length. On `shorter-trap`, the shortest word is `za` but the answer is `aba`. Length matters only when one word is the start of the other, and then the shorter one wins.

The Python code takes the right child first, as the pictures do. The other three take the left child first. Both read every leaf once, so the answer is the same.

### Cost

Each node writes one letter, and each leaf reads back up to `h` letters. That is O(n × h) time in the worst case. The row, the best word and the stack hold at most about `h` items each, so the space is O(h). Our own stack also means that a chain of 8,500 nodes can't overflow the call stack.
