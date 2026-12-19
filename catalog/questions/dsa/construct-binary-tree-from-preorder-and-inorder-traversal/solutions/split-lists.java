class Solution {
    // A piece is a node and the preorder and inorder lists of its subtree.
    private static class Piece {
        final TreeNode node;
        final int[] pre;
        final int[] ino;

        Piece(TreeNode node, int[] pre, int[] ino) {
            this.node = node;
            this.pre = pre;
            this.ino = ino;
        }
    }

    public TreeNode buildTree(int[] preorder, int[] inorder) {
        TreeNode root = new TreeNode(preorder[0]);
        Deque<Piece> work = new ArrayDeque<>();
        work.push(new Piece(root, preorder, inorder));
        while (!work.isEmpty()) {
            Piece piece = work.pop();
            TreeNode node = piece.node;
            int[] pre = piece.pre;
            int[] ino = piece.ino;
            int k = 0;
            while (ino[k] != pre[0]) {
                k++;
            }
            int[] leftPre = Arrays.copyOfRange(pre, 1, k + 1);
            int[] leftIno = Arrays.copyOfRange(ino, 0, k);
            int[] rightPre = Arrays.copyOfRange(pre, k + 1, pre.length);
            int[] rightIno = Arrays.copyOfRange(ino, k + 1, ino.length);
            if (leftPre.length > 0) {
                node.left = new TreeNode(leftPre[0]);
                work.push(new Piece(node.left, leftPre, leftIno));
            }
            if (rightPre.length > 0) {
                node.right = new TreeNode(rightPre[0]);
                work.push(new Piece(node.right, rightPre, rightIno));
            }
        }
        return root;
    }
}
