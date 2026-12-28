class Solution {
    public List<List<Integer>> closestNodes(TreeNode root, int[] queries) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            values.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        List<List<Integer>> answer = new ArrayList<>();
        for (int q : queries) {
            int lower = -1;
            int upper = -1;
            for (int v : values) {
                if (v <= q && (lower == -1 || v > lower)) lower = v;
                if (v >= q && (upper == -1 || v < upper)) upper = v;
            }
            answer.add(Arrays.asList(lower, upper));
        }
        return answer;
    }
}
