class Solution {
    public Node cloneGraph(Node node) {
        if (node == null) return null;
        return cloneFrom(node, new HashMap<>());
    }

    private Node cloneFrom(Node current, Map<Node, Node> copies) {
        if (copies.containsKey(current)) return copies.get(current);
        Node clone = new Node(current.val);
        copies.put(current, clone);
        for (Node x : current.neighbors) {
            clone.neighbors.add(cloneFrom(x, copies));
        }
        return clone;
    }
}
