class Solution {
    public int countTriplets(TreeNode root, int x) {
        if (root == null) {
            return 0;
        }
        int count = 0;
        // Each node waits with its depth and the values of its grandparent and parent. A 0 stands for a missing one.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<int[]> info = new ArrayDeque<>();
        nodes.push(root);
        info.push(new int[]{0, 0, 0});
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int[] f = info.pop();
            int depth = f[0];
            int grand = f[1];
            int parent = f[2];
            int total = grand + parent + node.val;
            // A node at depth 0 or 1 has no grandparent, so no triplet ends there.
            if (depth >= 2 && total > x) {
                count++;
            }
            if (node.left != null) {
                nodes.push(node.left);
                info.push(new int[]{depth + 1, parent, node.val});
            }
            if (node.right != null) {
                nodes.push(node.right);
                info.push(new int[]{depth + 1, parent, node.val});
            }
        }
        return count;
    }
}
