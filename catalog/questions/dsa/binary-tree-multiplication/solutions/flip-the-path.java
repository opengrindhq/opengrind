class Solution {
    private static class Entry {
        final TreeNode node;
        final String path;

        Entry(TreeNode node, String path) {
            this.node = node;
            this.path = path;
        }
    }

    public int mirrorProductSum(TreeNode root) {
        final long MOD = 1000000007L;
        if (root == null) return 0;
        long total = 0;
        // Each node waits with the moves that reach it from the root.
        Deque<Entry> todo = new ArrayDeque<>();
        todo.push(new Entry(root, ""));
        while (!todo.isEmpty()) {
            Entry entry = todo.pop();
            TreeNode node = entry.node;
            String path = entry.path;
            // Follow the same moves with left and right swapped.
            TreeNode mirror = root;
            for (int i = 0; i < path.length(); i++) {
                mirror = path.charAt(i) == 'L' ? mirror.right : mirror.left;
            }
            long product = (long) node.val * mirror.val;
            total = (total + product) % MOD;
            if (node.right != null) todo.push(new Entry(node.right, path + "R"));
            if (node.left != null) todo.push(new Entry(node.left, path + "L"));
        }
        return (int) total;
    }
}
