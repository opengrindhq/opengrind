class Solution {
    public void deleteNode(ListNode node) {
        ListNode current = node;
        while (current.next.next != null) {
            current.val = current.next.val;
            current = current.next;
        }
        current.val = current.next.val;
        current.next = null;
    }
}
