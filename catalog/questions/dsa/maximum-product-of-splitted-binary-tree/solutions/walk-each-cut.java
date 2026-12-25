class Solution {
    private long pieceTotal(TreeNode top) {
        long total = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(top);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            total += node.val;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return total;
    }

    public int maxProduct(TreeNode root) {
        long whole = pieceTotal(root);
        long best = 0;
        Deque<TreeNode> waiting = new ArrayDeque<>();
        waiting.push(root);
        while (!waiting.isEmpty()) {
            TreeNode above = waiting.pop();
            for (TreeNode below : new TreeNode[] {above.left, above.right}) {
                if (below == null) continue;
                waiting.push(below);
                // Cut the edge above this node, and walk everything under the cut from scratch.
                long piece = pieceTotal(below);
                long rest = whole - piece;
                long product = piece * rest;
                best = Math.max(best, product);
            }
        }
        return (int) (best % 1000000007L);
    }
}
