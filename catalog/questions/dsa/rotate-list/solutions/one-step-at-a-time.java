class Solution {
    public ListNode rotateRight(ListNode head, int k) {
        for (int shift = 0; shift < k; shift++) {
            if (head == null || head.next == null) return head;
            ListNode prev = null;
            ListNode tail = head;
            while (tail.next != null) {
                prev = tail;
                tail = tail.next;
            }
            prev.next = null;
            tail.next = head;
            head = tail;
        }
        return head;
    }
}
