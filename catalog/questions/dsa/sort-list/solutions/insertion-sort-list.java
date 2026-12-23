class Solution {
    public ListNode sortList(ListNode head) {
        ListNode dummy = new ListNode(0, null);
        ListNode node = head;
        while (node != null) {
            ListNode following = node.next;
            ListNode previous = dummy;
            while (previous.next != null && previous.next.val <= node.val) {
                previous = previous.next;
            }
            node.next = previous.next;
            previous.next = node;
            node = following;
        }
        return dummy.next;
    }
}
