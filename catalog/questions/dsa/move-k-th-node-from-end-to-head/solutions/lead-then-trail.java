class Solution {
    public ListNode moveKthFromEnd(ListNode head, int k) {
        ListNode lead = head;
        for (int i = 0; i < k; i++) lead = lead.next;
        ListNode prev = null;
        ListNode trail = head;
        while (lead != null) {
            lead = lead.next;
            prev = trail;
            trail = trail.next;
        }
        if (prev == null) return head;
        prev.next = trail.next;
        trail.next = head;
        return trail;
    }
}
