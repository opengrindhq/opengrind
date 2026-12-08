class Solution {
    public Node connect(Node root) {
        List<Node> level = new ArrayList<>();
        if (root != null) level.add(root);
        while (!level.isEmpty()) {
            for (int i = 0; i + 1 < level.size(); i++) level.get(i).next = level.get(i + 1);
            List<Node> below = new ArrayList<>();
            for (Node n : level) {
                if (n.left != null) below.add(n.left);
                if (n.right != null) below.add(n.right);
            }
            level = below;
        }
        return root;
    }
}
