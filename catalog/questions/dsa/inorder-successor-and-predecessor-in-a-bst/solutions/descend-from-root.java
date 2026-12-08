class Solution {
    public int[] inorderNeighbors(TreeNode root, int key) {
        int pred = -1;
        int succ = -1;
        TreeNode node = root;
        while (node.val != key) {
            if (key < node.val) {
                succ = node.val;
                node = node.left;
            } else {
                pred = node.val;
                node = node.right;
            }
        }
        if (node.left != null) {
            TreeNode cur = node.left;
            while (cur.right != null) cur = cur.right;
            pred = cur.val;
        }
        if (node.right != null) {
            TreeNode cur = node.right;
            while (cur.left != null) cur = cur.left;
            succ = cur.val;
        }
        return new int[]{pred, succ};
    }
}
