class Solution {
    public Node flatten(Node head) {
        walk(head);
        return head;
    }

    private Node walk(Node node) {
        Node last = null;
        while (node != null) {
            Node nxt = node.next;
            if (node.child != null) {
                Node childLast = walk(node.child);
                node.next = node.child;
                node.child = null;
                childLast.next = nxt;
                last = childLast;
            } else {
                last = node;
            }
            node = nxt;
        }
        return last;
    }
}
