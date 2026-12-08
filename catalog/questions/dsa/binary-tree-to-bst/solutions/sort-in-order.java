class Solution {
    public TreeNode binaryTreeToBst(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            nodes.add(node);
            node = node.right;
        }
        int[] values = new int[nodes.size()];
        for (int i = 0; i < values.length; i++) values[i] = nodes.get(i).val;
        Arrays.sort(values);
        for (int i = 0; i < values.length; i++) nodes.get(i).val = values[i];
        return root;
    }
}
