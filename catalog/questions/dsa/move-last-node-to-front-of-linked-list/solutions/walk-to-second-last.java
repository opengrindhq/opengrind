class Solution {
    public ListNode moveLastToFront(ListNode head) {
        if (head == null || head.next == null) return head;
        ListNode prev = head;
        while (prev.next.next != null) prev = prev.next;
        ListNode last = prev.next;
        prev.next = null;
        last.next = head;
        return last;
    }
}
