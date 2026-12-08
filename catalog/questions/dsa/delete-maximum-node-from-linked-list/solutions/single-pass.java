class Solution {
    public ListNode deleteMaxNode(ListNode head) {
        ListNode best = head;
        ListNode bestPrev = null;
        ListNode prev = null;
        for (ListNode cur = head; cur != null; cur = cur.next) {
            if (cur.val > best.val) {
                best = cur;
                bestPrev = prev;
            }
            prev = cur;
        }
        if (bestPrev == null) {
            return head.next;
        }
        bestPrev.next = best.next;
        return head;
    }
}
