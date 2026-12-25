import java.util.*;

class Solution {
    private Map<TreeNode, List<TreeNode>> adj;
    private List<TreeNode> leaves;

    private void build(TreeNode node, TreeNode parent) {
        if (node == null) return;
        adj.put(node, new ArrayList<>());
        if (parent != null) {
            adj.get(node).add(parent);
            adj.get(parent).add(node);
        }
        if (node.left == null && node.right == null) leaves.add(node);
        build(node.left, node);
        build(node.right, node);
    }

    public int countPairs(TreeNode root, int distance) {
        adj = new HashMap<>();
        leaves = new ArrayList<>();
        build(root, null);

        Set<TreeNode> leafSet = new HashSet<>(leaves);
        int total = 0;

        for (TreeNode leaf : leaves) {
            // found: the other leaves at most distance links from this one.
            List<TreeNode> found = new ArrayList<>();
            Deque<TreeNode> queue = new ArrayDeque<>();
            Map<TreeNode, Integer> visited = new HashMap<>();
            queue.add(leaf);
            visited.put(leaf, 0);
            while (!queue.isEmpty()) {
                TreeNode curr = queue.remove();
                int dist = visited.get(curr);
                if (dist > 0 && leafSet.contains(curr)) found.add(curr);
                if (dist < distance) {
                    for (TreeNode neighbor : adj.get(curr)) {
                        if (!visited.containsKey(neighbor)) {
                            visited.put(neighbor, dist + 1);
                            queue.add(neighbor);
                        }
                    }
                }
            }
            total += found.size();
        }

        // Each pair was found twice, once from each of its leaves.
        return total / 2;
    }
}
