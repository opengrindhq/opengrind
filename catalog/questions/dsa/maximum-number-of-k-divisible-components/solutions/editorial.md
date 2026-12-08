## Try every set of cuts

Each set of edges to remove gives a split. Try them all. For each split, add up the values in every piece and check that each total is divisible by k. Keep the largest piece count that passes. A tree with c removed edges has c + 1 pieces, so the count is easy to read off.

This is correct, but the number of sets doubles with each edge. It only works for a few dozen nodes. Time is O(2^n * n) and space is O(n).

## Pass remainders up

Root the tree at node 0. Look at every subtree from the bottom up. Keep the total of each subtree modulo k.

When a subtree's remainder is zero, its whole piece is divisible by k. Cut the edge above it and count one piece. Pass zero up to the parent, because that piece no longer adds to the parent's total. When the remainder is not zero, add it to the parent's remainder, modulo k.

The root is handled the same way. Its remainder is zero, because the total is divisible by k, so the root's piece is counted too.

Walk the tree with an explicit stack, not recursion. A path 30,000 nodes long would overflow a recursive walk. Time is O(n) and space is O(n).

## Walkthrough

Take three nodes, with edges 0-1 and 0-2, values 2, 1 and 3, and k = 2. Node 1 holds 1, so its remainder is 1 and it passes 1 up. Node 2 holds 3, so its remainder is 1 and it passes 1 up too. The root holds 2, and 2 + 1 + 1 = 4 is divisible by 2. That makes one piece, so the answer is 1.
