class Solution {
    public Node connect(Node root) {
        List<Node> depth = new ArrayList<>();
        if (root != null) depth.add(root);
        while (!depth.isEmpty()) {
            for (int i = 0; i + 1 < depth.size(); i++) {
                Node a = depth.get(i);
                Node b = depth.get(i + 1);
                a.next = b;
            }
            List<Node> below = new ArrayList<>();
            for (Node node : depth) {
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
            }
            depth = below;
        }
        return root;
    }
}
