class Solution {
    public void reorderList(ListNode head) {
        ListNode node = head;
        while (node != null && node.next != null) {
            ListNode prev = node;
            while (prev.next.next != null) {
                prev = prev.next;
            }
            ListNode last = prev.next;
            prev.next = null;
            last.next = node.next;
            node.next = last;
            node = last.next;
        }
    }
}
