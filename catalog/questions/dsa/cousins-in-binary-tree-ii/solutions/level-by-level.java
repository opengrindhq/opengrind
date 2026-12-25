class Solution {
    public TreeNode replaceValueInTree(TreeNode root) {
        root.val = 0;
        List<TreeNode> level = new ArrayList<>();
        level.add(root);
        while (!level.isEmpty()) {
            // Read every sibling group and the total of the next level before any value is written.
            List<List<TreeNode>> groups = new ArrayList<>();
            List<Long> groupSums = new ArrayList<>();
            List<TreeNode> nextLevel = new ArrayList<>();
            long nextTotal = 0;
            for (TreeNode node : level) {
                List<TreeNode> children = new ArrayList<>();
                if (node.left != null) {
                    children.add(node.left);
                }
                if (node.right != null) {
                    children.add(node.right);
                }
                long childrenSum = 0;
                for (TreeNode child : children) {
                    childrenSum += child.val;
                }
                groups.add(children);
                groupSums.add(childrenSum);
                nextTotal += childrenSum;
                nextLevel.addAll(children);
            }
            for (int g = 0; g < groups.size(); g++) {
                long cousinsSum = nextTotal - groupSums.get(g);
                for (TreeNode child : groups.get(g)) {
                    child.val = (int) cousinsSum;
                }
            }
            level = nextLevel;
        }
        return root;
    }
}
