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
        ListNode node = slow;
        while (node != null) {
            ListNode next = node.next; // save the rest of the list before turning the link
            node.next = prev;
            prev = node;
            node = next;
        }
        // Walk the first half and the reversed second half together.
        int best = 0;
        ListNode first = head, second = prev;
        while (second != null) {
            int pair = first.val + second.val;
            best = Math.max(best, pair);
            first = first.next;
            second = second.next;
        }
        return best;
    }
}
