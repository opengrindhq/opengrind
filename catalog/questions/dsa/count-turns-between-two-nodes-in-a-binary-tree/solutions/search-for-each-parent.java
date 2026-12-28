class Solution {
    private TreeNode findParent(TreeNode root, int child) {
        // Search from the root, level by level, for the node whose child is `child`.
        List<TreeNode> nodes = new ArrayList<>();
        nodes.add(root);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) {
                if (node.left.val == child) return node;
                nodes.add(node.left);
            }
            if (node.right != null) {
                if (node.right.val == child) return node;
                nodes.add(node.right);
            }
        }
        throw new IllegalArgumentException("value not in tree");
    }

    private List<Character> climbToRoot(TreeNode root, int value) {
        List<Character> labels = new ArrayList<>();
        while (value != root.val) {
            TreeNode found = findParent(root, value);
            char label = found.left != null && found.left.val == value ? 'L' : 'R';
            value = found.val;
            labels.add(label);
        }
        return labels;
    }

    public int countTurns(TreeNode root, int source, int destination) {
        List<Character> sourceLabels = climbToRoot(root, source);
        List<Character> destLabels = climbToRoot(root, destination);

        // Both climbs end with the same labels once they are on the same nodes. Count those.
        int shared = 0;
        while (shared < Math.min(sourceLabels.size(), destLabels.size())
                && sourceLabels.get(sourceLabels.size() - 1 - shared).equals(destLabels.get(destLabels.size() - 1 - shared))) {
            shared++;
        }

        // The path climbs from source, then goes down to destination, without the shared part.
        List<Character> path = new ArrayList<>(sourceLabels.subList(0, sourceLabels.size() - shared));
        for (int i = destLabels.size() - 1 - shared; i >= 0; i--) path.add(destLabels.get(i));
        int turns = 0;
        for (int i = 1; i < path.size(); i++) {
            if (!path.get(i).equals(path.get(i - 1))) turns++;
        }
        return turns;
    }
}
