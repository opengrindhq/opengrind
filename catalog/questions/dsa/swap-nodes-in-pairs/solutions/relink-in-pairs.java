class Solution {
    public ListNode swapPairs(ListNode head) {
        ListNode dummy = new ListNode(0);
        dummy.next = head;
        ListNode front = dummy;
        while (front.next != null && front.next.next != null) {
            ListNode first = front.next;
            ListNode second = first.next;
            first.next = second.next;
            second.next = first;
            front.next = second;
            front = first;
        }
        return dummy.next;
    }
}
