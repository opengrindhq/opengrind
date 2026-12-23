class Solution {
    public Node flatten(Node head) {
        walk(head);
        return head;
    }

    // Flattens the list that starts at node, and returns the last node of the result.
    private Node walk(Node node) {
        Node last = null;
        while (node != null) {
            Node rest = node.next;  // save it: the splice overwrites this link
            if (node.child != null) {
                Node first = node.child;
                Node tail = walk(first);  // the child list is flat now, and ends at tail
                node.next = first;
                first.prev = node;
                node.child = null;
                tail.next = rest;
                if (rest != null) rest.prev = tail;
                last = tail;
            } else {
                last = node;
            }
            node = rest;
        }
        return last;
    }
}
