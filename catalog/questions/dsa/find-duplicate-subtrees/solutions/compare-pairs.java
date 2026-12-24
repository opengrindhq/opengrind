class Solution {
    public TreeNode[] findDuplicateSubtrees(TreeNode root) {
        // Every node, level by level: the list grows while it is walked.
        List<TreeNode> nodes = new ArrayList<>();
        nodes.add(root);
        for (int k = 0; k < nodes.size(); k++) {
            TreeNode each = nodes.get(k);
            if (each.left != null) nodes.add(each.left);
            if (each.right != null) nodes.add(each.right);
        }
        List<TreeNode> answer = new ArrayList<>();
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            // The first earlier node with the same subtree, or -1.
            int match = -1;
            for (int j = 0; j < i && match < 0; j++) {
                if (same(node, nodes.get(j))) match = j;
            }
            boolean reported = false;
            if (match >= 0) {
                for (TreeNode kept : answer) {
                    if (same(node, kept)) {
                        reported = true;
                        break;
                    }
                }
            }
            if (match >= 0 && !reported) answer.add(node);
        }
        return answer.toArray(new TreeNode[0]);
    }

    // Two missing children match; a node never matches a missing child.
    private boolean same(TreeNode a, TreeNode b) {
        if (a == null || b == null) return a == b;
        return a.val == b.val && same(a.left, b.left) && same(a.right, b.right);
    }
}
