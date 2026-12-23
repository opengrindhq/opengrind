class Solution {
    public ListNode deleteMiddle(ListNode head) {
        ListNode prev = null; // the node just before slow
        ListNode fast = head;
        ListNode slow = head;
        while (fast != null && fast.next != null) {
            fast = fast.next.next;
            prev = slow;
            slow = slow.next;
        }
        if (prev == null) { // one node: the middle is the head itself
            return head.next;
        }
        prev.next = slow.next;
        return head;
    }
}
