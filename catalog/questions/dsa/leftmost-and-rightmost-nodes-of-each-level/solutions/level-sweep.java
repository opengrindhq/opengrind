class Solution {
    public int[] cornerValues(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        List<TreeNode> level = new ArrayList<>();
        if (root != null) level.add(root);
        while (!level.isEmpty()) {
            // level reads left to right, so its first and last nodes are the two ends. A lone node is written once.
            result.add(level.get(0).val);
            if (level.size() > 1) result.add(level.get(level.size() - 1).val);
            List<TreeNode> nextLevel = new ArrayList<>();
            for (TreeNode node : level) {
                if (node.left != null) nextLevel.add(node.left);
                if (node.right != null) nextLevel.add(node.right);
            }
            level = nextLevel;
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
