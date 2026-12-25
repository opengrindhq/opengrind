class Solution {
    public int[] getAllElements(TreeNode root1, TreeNode root2) {
        int[] first = inOrder(root1);
        int[] second = inOrder(root2);
        int[] out = new int[first.length + second.length];
        int i = 0, j = 0, k = 0;
        while (i < first.length && j < second.length) {
            if (first[i] <= second[j]) {
                out[k++] = first[i++];
            } else {
                out[k++] = second[j++];
            }
        }
        while (i < first.length) out[k++] = first[i++];
        while (j < second.length) out[k++] = second[j++];
        return out;
    }

    // The values of one tree, smallest first, walked with an explicit stack.
    private int[] inOrder(TreeNode root) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (node != null || !stack.isEmpty()) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode top = stack.pop();
            values.add(top.val);
            node = top.right;
        }
        int[] array = new int[values.size()];
        for (int t = 0; t < array.length; t++) array[t] = values.get(t);
        return array;
    }
}
