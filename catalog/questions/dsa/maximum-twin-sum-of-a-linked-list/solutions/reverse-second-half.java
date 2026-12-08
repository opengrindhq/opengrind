class Solution {
    public int pairSum(ListNode head) {
        // A slow pointer stops at the start of the second half when the fast pointer reaches the end.
        ListNode slow = head, fast = head;
        while (fast != null && fast.next != null) {
            slow = slow.next;
            fast = fast.next.next;
        }
        // Reverse the second half in place.
        ListNode prev = null;
        while (slow != null) {
            ListNode next = slow.next;
            slow.next = prev;
            prev = slow;
            slow = next;
        }
        // Walk the first half and the reversed second half together.
        int best = 0;
        ListNode first = head, second = prev;
        while (second != null) {
            best = Math.max(best, first.val + second.val);
            first = first.next;
            second = second.next;
        }
        return best;
    }
}
