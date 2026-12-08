## Walk the piece below every edge

Start with the total of the whole tree, `S`. Each edge splits the tree into two pieces. Cut the edge above a node, and the piece below it has some total `s`, while the other piece has `S - s`. So each cut gives the product `s * (S - s)`.

The direct way is to walk the piece below each edge and add its values. That is correct, but each walk can touch every node, so for 50,000 nodes the total work is O(n²). A line of nodes makes it about a billion steps.

## Total every piece in one pass

The piece below a node is that node's own value plus the pieces below its two children. So the pieces can be built from the bottom up in one pass.

List the nodes in breadth-first order, so each parent comes before its children. Going backwards through that list, add each node's total into its parent's. When the pass is done, every node holds the total of the piece below it. Then each non-root node gives one cut, with product `piece * (S - piece)`. The root is skipped, since cutting nothing is not a cut.

Take the first example, the tree `[7, 2, 4, 9, 1]`. The list is 7, 2, 4, 9, 1. Going backwards, the 9 and the 1 are added into the 2, making it 12. The 4 keeps 4. The 2's 12 is added into the 7, which gives the whole total `S = 23`. The cuts are: above the 2, `12 * 11 = 132`; above the 4, `4 * 19 = 76`; above the 9, `9 * 14 = 126`; above the 1, `1 * 22 = 22`. The best is 132.

Keep the largest exact product, and take the remainder modulo 10^9 + 7 once at the end. Reducing each product first can change which cut wins.

The method takes O(n) time and O(n) space.
