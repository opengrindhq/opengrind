## Try every choice

For each chest there are two answers: open it, or leave it shut. Opening it means its two children must stay shut. Leaving it shut lets each child choose again. The function below tries both and keeps the larger. It is correct, but it runs the same subtrees again and again, so the work grows exponentially with the number of chests: O(2^n) in the worst case. The recursion uses O(h) space, where h is the height of the tree.

## Pair of totals per chest

Each chest's choice only touches its parent and its children. So every subtree can summarise itself with two numbers, computed from its children's two numbers:

- The best total with this chest opened is its gold, plus each child's best total with that child shut.
- The best total with this chest shut is, for each child, the better of that child's two totals, added together.

Work from the leaves up, and the root's two numbers settle the answer. Each chest is visited once, so the time is O(n), and the space is O(h) for the recursion.

Take the first example, `[5, 1, 4, null, 2]`. Chest 2 gives (2, 0). Chest 1 has only the child 2 on its right, so it gives opened 1 + 0 = 1 and shut max(0, 0) + max(2, 0) = 2, giving (1, 2). Chest 4 is a leaf and gives (4, 0). The root 5 is opened for 5 + 2 + 0 = 7, or shut for max(1, 2) + max(4, 0) = 6. The answer is 7.
