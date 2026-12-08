class Solution {
    public Node insertNode(Node head, int k, int val) {
        Node node = new Node(val, null, null);
        if (k == 0) {
            node.next = head;
            if (head != null) head.prev = node;
            return node;
        }
        Node before = head;
        for (int i = 0; i < k - 1; i++) before = before.next;
        Node after = before.next;
        node.prev = before;
        node.next = after;
        before.next = node;
        if (after != null) after.prev = node;
        return head;
    }
}
