class Solution {
    private boolean walk(TreeNode node, TreeNode goal, List<TreeNode> path) {
        if (node == null) return false;
        path.add(node);
        if (node == goal || walk(node.left, goal, path) || walk(node.right, goal, path)) return true;
        path.remove(path.size() - 1);
        return false;
    }

    private List<TreeNode> rootPath(TreeNode root, TreeNode goal) {
        List<TreeNode> path = new ArrayList<>();
        walk(root, goal, path);
        return path;
    }

    public int[] distanceK(TreeNode root, TreeNode target, int k) {
        List<TreeNode> targetPath = rootPath(root, target);
        List<Integer> answer = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            List<TreeNode> path = rootPath(root, node);
            int shared = 0;
            while (shared < path.size() && shared < targetPath.size()
                    && path.get(shared) == targetPath.get(shared)) {
                shared++;
            }
            // The paths split after their last shared node, at index shared - 1.
            int up = targetPath.size() - shared;  // edges from target up to that node
            int down = path.size() - shared;      // edges from there down to node
            int distance = up + down;
            if (distance == k) answer.add(node.val);
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) stack.push(child);
            }
        }
        return answer.stream().mapToInt(Integer::intValue).toArray();
    }
}
