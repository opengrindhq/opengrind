class Solution {
    public TreeNode encodeNary(int[] tokens) {
        int rootLabel = tokens[0];
        TreeNode root = new TreeNode(rootLabel);
        Map<Integer, TreeNode> nodes = new HashMap<>();
        nodes.put(rootLabel, root);
        List<Integer> order = new ArrayList<>();
        order.add(rootLabel);
        int pos = 1;
        for (int qi = 0; qi < order.size(); qi++) {
            int parent = order.get(qi);
            TreeNode node = nodes.get(parent);
            List<Integer> children = new ArrayList<>();
            while (tokens[pos] != -1) children.add(tokens[pos++]);
            pos++;
            if (children.isEmpty()) continue;
            for (int c : children) nodes.put(c, new TreeNode(c));
            node.left = nodes.get(children.get(0));
            for (int i = 0; i + 1 < children.size(); i++) nodes.get(children.get(i)).right = nodes.get(children.get(i + 1));
            order.addAll(children);
        }
        return root;
    }
}
