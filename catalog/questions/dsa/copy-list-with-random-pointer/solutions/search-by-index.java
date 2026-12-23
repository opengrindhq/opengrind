class Solution {
    public Node copyRandomList(Node head) {
        List<Node> nodes = new ArrayList<>();
        List<Node> copies = new ArrayList<>();
        for (Node node = head; node != null; node = node.next) {
            nodes.add(node);
            copies.add(new Node(node.val));
        }
        for (int i = 0; i < nodes.size(); i++) {
            Node node = nodes.get(i);
            Node copy = copies.get(i);
            if (i + 1 < nodes.size()) copy.next = copies.get(i + 1);
            if (node.random != null) {
                int j = 0;
                while (nodes.get(j) != node.random) j++;  // compare nodes, not values
                copy.random = copies.get(j);
            }
        }
        return copies.isEmpty() ? null : copies.get(0);
    }
}
