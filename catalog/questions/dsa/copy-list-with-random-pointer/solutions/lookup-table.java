class Solution {
    public Node copyRandomList(Node head) {
        Map<Node, Node> copies = new HashMap<>();  // each original node -> its copy
        for (Node node = head; node != null; node = node.next) {
            Node copy = new Node(node.val);
            copies.put(node, copy);
        }
        copies.put(null, null);  // an empty link is copied as an empty link
        for (Node node = head; node != null; node = node.next) {
            Node copy = copies.get(node);
            copy.next = copies.get(node.next);
            copy.random = copies.get(node.random);
        }
        return copies.get(head);
    }
}
