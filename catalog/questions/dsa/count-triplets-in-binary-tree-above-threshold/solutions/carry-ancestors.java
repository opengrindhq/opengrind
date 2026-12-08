class Solution {
    public int countTriplets(TreeNode root, int x) {
        if (root == null) {
            return 0;
        }
        int count = 0;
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
            if (depth >= 2 && grand + parent + node.val > x) {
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
