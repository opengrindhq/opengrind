class Solution {
    public int[] findCousins(TreeNode root, int target) {
        // parents.get(i) is the parent of level.get(i). The root has no parent.
        List<TreeNode> level = new ArrayList<>();
        List<TreeNode> parents = new ArrayList<>();
        level.add(root);
        parents.add(null);
        while (!level.isEmpty()) {
            int found = -1;
            for (int i = 0; i < level.size(); i++) {
                if (level.get(i).val == target) {
                    found = i;
                    break;
                }
            }
            if (found >= 0) {
                TreeNode targetParent = parents.get(found);
                List<Integer> cousins = new ArrayList<>();
                // The target and its sibling share targetParent. Every other node here is a cousin.
                for (int i = 0; i < level.size(); i++) {
                    if (parents.get(i) != targetParent) {
                        cousins.add(level.get(i).val);
                    }
                }
                Collections.sort(cousins);
                int[] result = new int[cousins.size()];
                for (int i = 0; i < result.length; i++) {
                    result[i] = cousins.get(i);
                }
                return result;
            }
            List<TreeNode> nextLevel = new ArrayList<>();
            List<TreeNode> nextParents = new ArrayList<>();
            for (TreeNode node : level) {
                if (node.left != null) {
                    nextLevel.add(node.left);
                    nextParents.add(node);
                }
                if (node.right != null) {
                    nextLevel.add(node.right);
                    nextParents.add(node);
                }
            }
            level = nextLevel;
            parents = nextParents;
        }
        return new int[0];
    }
}
