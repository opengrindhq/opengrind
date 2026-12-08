class Solution {
    public Node reverse(Node head) {
        Node last = null;
        while (head != null) {
            Node after = head.next;
            head.next = last;

            last = head;
            head = after;
        }
        return last;
    }
}
