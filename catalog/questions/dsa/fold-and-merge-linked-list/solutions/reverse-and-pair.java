class Solution {
    public ListNode foldAndMerge(ListNode head) {
        int count = 0;
        for (ListNode node = head; node != null; node = node.next) count++;
        int half = count / 2;
        ListNode prev = null;
        ListNode cur = head;
        for (int i = 0; i < half; i++) {
            ListNode nxt = cur.next;
            cur.next = prev;
            prev = cur;
            cur = nxt;
        }
        ListNode dummy = new ListNode(0, null);
        ListNode tail = dummy;
        ListNode first = prev, second = cur;
        while (first != null && second != null) {
            tail.next = new ListNode(first.val * second.val, null);
            tail = tail.next;
            first = first.next;
            second = second.next;
        }
        return dummy.next;
    }
}
