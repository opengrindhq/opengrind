class Solution {
    public int pseudoPalindromicPaths(TreeNode root) {
        int count = 0;
        // Each node waits with the digits above it.
        Deque<TreeNode> stack = new ArrayDeque<>();
        Deque<List<Integer>> paths = new ArrayDeque<>();
        stack.push(root);
        paths.push(new ArrayList<>());
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            List<Integer> path = new ArrayList<>(paths.pop());  // a new copy at every node
            path.add(node.val);
            if (node.left == null && node.right == null) {
                List<Integer> oddDigits = new ArrayList<>();
                for (int d = 1; d <= 9; d++) {
                    if (Collections.frequency(path, d) % 2 == 1) oddDigits.add(d);
                }
                if (oddDigits.size() <= 1) count++;
            } else {
                if (node.left != null) {
                    stack.push(node.left);
                    paths.push(path);
                }
                if (node.right != null) {
                    stack.push(node.right);
                    paths.push(path);
                }
            }
        }
        return count;
    }
}
