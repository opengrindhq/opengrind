class Solution {
    public TreeNode canMerge(TreeNode[] trees) {
        int n = trees.length;
        Map<Integer, Integer> rootOf = new HashMap<>();
        for (int i = 0; i < n; i++) rootOf.put(trees[i].val, i);

        Map<Integer, Integer> attached = new HashMap<>();
        List<TreeNode> leaves = new ArrayList<>();
        List<Integer> targets = new ArrayList<>();
        long total = 0;
        for (int i = 0; i < n; i++) {
            Deque<TreeNode> stack = new ArrayDeque<>();
            stack.push(trees[i]);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                total++;
                if (node.left == null && node.right == null && node != trees[i] && rootOf.containsKey(node.val)) {
                    int match = rootOf.get(node.val);
                    leaves.add(node);
                    targets.add(match);
                    attached.merge(node.val, 1, Integer::sum);
                }
                if (node.left != null) stack.push(node.left);
                if (node.right != null) stack.push(node.right);
            }
        }
        for (int count : attached.values()) {
            if (count > 1) return null;
        }
        List<Integer> finals = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (!attached.containsKey(trees[i].val)) finals.add(i);
        }
        if (finals.size() != 1) return null;

        for (int k = 0; k < leaves.size(); k++) {
            TreeNode other = trees[targets.get(k)];
            leaves.get(k).left = other.left;
            leaves.get(k).right = other.right;
        }

        TreeNode root = trees[finals.get(0)];
        long seen = 0;
        Integer prev = null;
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (node != null || !stack.isEmpty()) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            if (prev != null && node.val <= prev) return null;
            prev = node.val;
            seen++;
            node = node.right;
        }
        return seen == total - (n - 1) ? root : null;
    }
}
