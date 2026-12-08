class Solution {
    public Node copyRandomList(Node head) {
        Map<Node, Node> copies = new HashMap<>();
        copies.put(null, null);
        for (Node n = head; n != null; n = n.next) {
            copies.put(n, new Node(n.val));
        }
        for (Node n = head; n != null; n = n.next) {
            Node copy = copies.get(n);
            copy.next = copies.get(n.next);
            copy.random = copies.get(n.random);
        }
        return copies.get(head);
    }
}
