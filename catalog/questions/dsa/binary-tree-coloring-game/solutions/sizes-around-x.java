class Solution {
    public boolean btreeGameWinningMove(TreeNode root, int n, int x) {
        int[] sides = new int[2];  // the sizes below the left and right children of x
        subtreeSize(root, x, sides);
        // Whatever is not x and not below x is in the third piece.
        int above = n - 1 - sides[0] - sides[1];
        int biggest = Math.max(Math.max(sides[0], sides[1]), above);
        return biggest > n / 2;
    }

    int subtreeSize(TreeNode node, int x, int[] sides) {
        if (node == null) return 0;
        int left = subtreeSize(node.left, x, sides);
        int right = subtreeSize(node.right, x, sides);
        if (node.val == x) {
            sides[0] = left;
            sides[1] = right;
        }
        int size = 1 + left + right;
        return size;
    }
}
