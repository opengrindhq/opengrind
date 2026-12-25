class Solution {
    public TreeNode binaryTreeToBst(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        int count = 0;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            nodes.add(node);
            count = nodes.size();
            node = node.right;
        }
        int[] values = new int[count];
        int size = 0;
        for (TreeNode n : nodes) {
            int taken = n.val;
            int i = size;
            size++;
            while (i > 0 && values[i - 1] > taken) {
                values[i] = values[i - 1];
                i--;
            }
            values[i] = taken;
        }
        for (int k = 0; k < count; k++) nodes.get(k).val = values[k];
        return root;
    }
}
