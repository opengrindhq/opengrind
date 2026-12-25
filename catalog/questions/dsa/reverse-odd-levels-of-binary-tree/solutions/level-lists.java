class Solution {
    public TreeNode reverseOddLevels(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        if (root != null) nodes.add(root);
        int level = 0;
        while (!nodes.isEmpty()) {
            boolean odd = level % 2 == 1;
            List<Integer> values = new ArrayList<>();
            for (TreeNode node : nodes) values.add(node.val);
            List<Integer> newValues = new ArrayList<>(values);
            if (odd) Collections.reverse(newValues);
            for (int i = 0; i < nodes.size(); i++) nodes.get(i).val = newValues.get(i);
            // Values move, nodes don't, so the children still come out left to right.
            List<TreeNode> nextNodes = new ArrayList<>();
            for (TreeNode node : nodes) {
                if (node.left != null) {
                    nextNodes.add(node.left);
                    nextNodes.add(node.right);
                }
            }
            nodes = nextNodes;
            level++;
        }
        return root;
    }
}
