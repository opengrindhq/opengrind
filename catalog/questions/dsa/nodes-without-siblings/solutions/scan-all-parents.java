class Solution {
    public int[] nodesWithoutSiblings(TreeNode root) {
        if (root == null) return new int[0];
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        List<Integer> result = new ArrayList<>();
        long looks = 0;  // how many nodes all the searches looked at
        for (TreeNode node : nodes) {
            if (node == root) continue;
            for (TreeNode parent : nodes) {
                looks++;
                if (parent.left == node || parent.right == node) {
                    if (parent.left == null || parent.right == null) result.add(node.val);
                    break;
                }
            }
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
