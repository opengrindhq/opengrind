class Solution {
    private static class Task {
        final int lo;
        final int hi;
        final TreeNode parent;
        final String side;

        Task(int lo, int hi, TreeNode parent, String side) {
            this.lo = lo;
            this.hi = hi;
            this.parent = parent;
            this.side = side;
        }
    }

    public TreeNode buildTree(int[] preorder, int[] inorder) {
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < inorder.length; i++) {
            position.put(inorder[i], i);
        }
        Deque<Task> tasks = new ArrayDeque<>();
        tasks.push(new Task(0, inorder.length, null, null));
        TreeNode root = null;
        int nextIndex = 0;
        while (!tasks.isEmpty()) {
            Task task = tasks.pop();
            if (task.lo >= task.hi) {
                continue;
            }
            int value = preorder[nextIndex++];
            TreeNode node = new TreeNode(value);
            int mid = position.get(value);
            if (task.parent == null) {
                root = node;
            } else if ("left".equals(task.side)) {
                task.parent.left = node;
            } else {
                task.parent.right = node;
            }
            tasks.push(new Task(mid + 1, task.hi, node, "right"));
            tasks.push(new Task(task.lo, mid, node, "left"));
        }
        return root;
    }
}
