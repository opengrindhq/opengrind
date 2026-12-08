class Solution {
    public int[] distanceK(TreeNode root, TreeNode target, int k) {
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        parent.put(root, null);
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    stack.push(child);
                }
            }
        }

        Set<TreeNode> seen = new HashSet<>();
        seen.add(target);
        List<TreeNode> layer = new ArrayList<>();
        layer.add(target);
        for (int step = 0; step < k; step++) {
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : layer) {
                for (TreeNode near : new TreeNode[]{node.left, node.right, parent.get(node)}) {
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
