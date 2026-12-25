class Solution {
    public int[] getAllElements(TreeNode root1, TreeNode root2) {
        List<Integer> values = new ArrayList<>();
        for (TreeNode root : new TreeNode[] {root1, root2}) {
            Deque<TreeNode> stack = new ArrayDeque<>();
            if (root != null) stack.push(root);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                values.add(node.val);
                if (node.left != null) stack.push(node.left);
                if (node.right != null) stack.push(node.right);
            }
        }
        Collections.sort(values);
        int[] array = new int[values.size()];
        for (int t = 0; t < array.length; t++) array[t] = values.get(t);
        return array;
    }
}
