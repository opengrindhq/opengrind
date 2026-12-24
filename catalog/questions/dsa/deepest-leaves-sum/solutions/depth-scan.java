class Solution {
    public int deepestLeavesSum(TreeNode root) {
        int answer = 0;
        int depth = 0;
        while (true) {
            int total = 0;
            boolean found = false;
            // Two stacks side by side: a node, and the depth it sits at.
            ArrayDeque<TreeNode> stack = new ArrayDeque<>();
            ArrayDeque<Integer> depths = new ArrayDeque<>();
            stack.push(root);
            depths.push(0);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                int d = depths.pop();
                if (d == depth) {
                    total += node.val;
                    found = true;
                } else {
                    if (node.left != null) {
                        stack.push(node.left);
                        depths.push(d + 1);
                    }
                    if (node.right != null) {
                        stack.push(node.right);
                        depths.push(d + 1);
                    }
                }
            }
            if (!found) return answer;
            answer = total;
            depth++;
        }
    }
}
