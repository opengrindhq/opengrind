class Solution {
    public int findClosestLeaf(TreeNode root, int k) {
        // Build the neighbour lists once: each node's children and its parent.
        Map<TreeNode, List<TreeNode>> near = new HashMap<>();
        List<TreeNode> nodes = new ArrayList<>();
        TreeNode target = null;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        near.put(root, new ArrayList<>());
        while (!stack.isEmpty()) {
            TreeNode current = stack.pop();
            nodes.add(current);
            if (current.val == k) target = current;
            for (TreeNode child : new TreeNode[]{current.left, current.right}) {
                if (child != null) {
                    near.get(current).add(child);
                    near.put(child, new ArrayList<>());
                    near.get(child).add(current);
                    stack.push(child);
                }
            }
        }
        int bestD = -1;
        int bestVal = -1;
        for (TreeNode leaf : nodes) {
            if (leaf.left != null || leaf.right != null) continue;
            // Walk from this leaf and count the edges to the target.
            Map<TreeNode, Integer> dist = new HashMap<>();
            dist.put(leaf, 0);
            List<TreeNode> queue = new ArrayList<>();
            queue.add(leaf);
            for (int head = 0; head < queue.size(); head++) {
                TreeNode node = queue.get(head);
                int edges = dist.get(node); // from this leaf to node
                if (node == target) break;
                for (TreeNode nb : near.get(node)) {
                    if (!dist.containsKey(nb)) {
                        dist.put(nb, edges + 1);
                        queue.add(nb);
                    }
                }
            }
            int d = dist.get(target);
            if (bestD == -1 || d < bestD || (d == bestD && leaf.val < bestVal)) {
                bestD = d;
                bestVal = leaf.val;
            }
        }
        return bestVal;
    }
}
