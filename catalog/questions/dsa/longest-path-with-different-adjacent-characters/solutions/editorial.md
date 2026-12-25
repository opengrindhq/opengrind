## Walk outwards from every node

The longest path can start and end anywhere in the tree. Nothing tells us which node to begin from.

So try them all. From each node, walk outward along every edge whose two letters differ, and never turn straight back. Count the nodes on the way, and keep the longest count.

The picture below does this on the first example. One edge joins two nodes with the same letter, so no walk crosses it. Watch how much of the tree each new start walks again.

<figure data-figure="every-start"></figure>

This is correct, because a tree has only one path between two nodes. Starting at one end of the best path must reach the other end.

But each of the `n` starts can walk all `n` nodes. With 100,000 nodes that is up to 10 billion steps: O(n²) time, and O(n) space.

## Bottom-up chains, combine the two best children

Many walks cross the same edges and learn the same thing. We want each node to do its work once.

**Every path has exactly one highest node, the one nearest the root.** From there the path only goes down, on at most two sides. The picture below shows this for the longest path of the fourth example.

<figure data-figure="highest-node"></figure>

So take each node `v` in turn as the highest. Call the longest valid path that starts at a node and only goes down its **chain**. A child can bring its chain to `v` when the two letters differ. Let `first` and `second` be the two longest chains brought, or 0 where there is none. Two different sums come out:

- **The best path through `v`** uses both sides: `through = first + 1 + second`. It competes for the answer.
- **The chain of `v`** uses one side: `chain = first + 1`. The parent gets this one, because a path that already used both sides can't also go up.

A node needs its children's chains first. So list the nodes from the root outward (breadth-first order), where every parent comes before its children. Then go through that list backwards. Working out small answers below to build the one above is called tree DP, short for dynamic programming on a tree.

In the picture below, watch node 3. It joins two sides for its own path, but hands only one of them up.

<figure data-figure="settle"></figure>

### Why it's correct

The longest path has some highest node. When that node's turn comes, its children's chains are final, and the path's sides are at most two of them. The two longest chains are at least as long as those sides. They sit under different children, so joining them never repeats a node.

### Near misses

**Checking letters too late.** On `same-letter-branch`, the root and one child both hold `a`. Joining that child's chain anyway gives 5, not 3.

**Handing up both sides.** If the parent gets `first + 1 + second`, it builds a path with a fork in it. On `caterpillar` that returns 7, not 5.

**Going by node number.** In the fourth example, node 1 hangs from node 3. Counting down from the largest number settles node 3 before node 1 is ready, and returns 4, not 5.

**Recursion.** A recursive version gives the same sums. But on a line of 100,000 nodes it nests 100,000 calls, which can overflow the call stack. The stored order needs no nesting.

### Cost

Building the order looks at each node once, and the pass back looks at each child once, from its parent. That is O(n) time. The child lists, the order and the chains take O(n) space.
