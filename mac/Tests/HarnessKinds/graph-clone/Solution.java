class Solution {
    private final Map<Node, Node> copies = new HashMap<>();

    public Node cloneGraph(Node node) {
        if (node == null) return null;
        return copy(node);
    }

    private Node copy(Node n) {
        if (copies.containsKey(n)) return copies.get(n);
        Node c = new Node(n.val);
        copies.put(n, c);
        for (Node x : n.neighbors) c.neighbors.add(copy(x));
        return c;
    }
}
