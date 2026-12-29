class Solution {
    private List<Integer> gather(Node node) {
        List<Integer> leaves = new ArrayList<>();
        if (node.children.isEmpty()) {
            leaves.add(node.val);
            return leaves;
        }
        List<List<Integer>> parts = new ArrayList<>();
        for (Node child : node.children) parts.add(gather(child));
        // Every value below this node is copied into a new list.
        for (List<Integer> part : parts) {
            for (int value : part) leaves.add(value);
        }
        return leaves;
    }

    public int sumLeafNodes(Node root) {
        if (root == null) return 0;
        int total = 0;
        for (int value : gather(root)) total += value;
        return total;
    }
}
