## Test every line through each tree

A tree is on the fence exactly when some straight line passes through it with every other tree on one side of the line, or on the line itself. So for each tree `p`, try every other tree `q` as a partner. Work out which side of the line from `p` to `q` each tree lies on. If, for some partner `q`, no tree is strictly on the left while another is strictly on the right, then `p` is on the fence.

A single tree has no partner, so it is the one case to handle directly: it is the whole fence.

Cost: there are n trees, each with n partners, and each test looks at n trees. That is O(n^3) time, far too slow for 3,000 trees. It is still useful as a check on the faster idea.

## Sort, then build the lower and upper chains

Sort the trees by x, then by y. Walk them from left to right to build the lower chain. Keep a stack. Before pushing a new tree, pop the top tree while the last two trees and the new one make a clockwise turn. Then walk the sorted trees backwards in the same way to build the upper chain. The fence is the union of the two chains, with repeats removed.

Only clockwise turns are popped. A straight turn keeps the middle tree, because a tree on a straight stretch of the fence is on the fence.

Take the trees `[[0,1],[1,3],[2,0],[3,1],[4,2]]`, already in order from left to right. For the lower chain, the turn through (1,3) is clockwise when (2,0) arrives, so (1,3) is popped. The chain becomes (0,1), (2,0), (3,1), (4,2). The turn through (3,1) is straight, so it stays. The upper chain is (4,2), (1,3), (0,1). The union has all five trees.

Cost: sorting takes O(n log n). Each chain is O(n), since each tree is pushed and popped at most once. The total is O(n log n) time and O(n) space.
