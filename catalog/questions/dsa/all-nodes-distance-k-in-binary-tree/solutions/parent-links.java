class Solution {
    public int[] distanceK(TreeNode root, TreeNode target, int k) {
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        parent.put(root, null);
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode current = stack.pop();
            for (TreeNode child : new TreeNode[]{current.left, current.right}) {
                if (child != null) {
                    parent.put(child, current);
                    stack.push(child);
                }
            }
        }

        Set<TreeNode> seen = new HashSet<>();
        seen.add(target);
        List<TreeNode> layer = new ArrayList<>();
        layer.add(target);
        for (int steps = 1; steps <= k; steps++) {
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : layer) {
                TreeNode above = parent.get(node);
                for (TreeNode near : new TreeNode[]{node.left, node.right, above}) {
                    if (near != null && seen.add(near)) next.add(near);
                }
            }
            layer = next;
        }

        int[] answer = new int[layer.size()];
        for (int i = 0; i < layer.size(); i++) answer[i] = layer.get(i).val;
        return answer;
    }
}
