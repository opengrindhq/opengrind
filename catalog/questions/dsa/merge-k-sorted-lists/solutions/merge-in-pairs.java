class Solution {
    public ListNode mergeKLists(ListNode[] lists) {
        if (lists.length == 0) return null;
        ListNode[] pending = lists.clone();
        int count = pending.length;
        while (count > 1) {
            int kept = 0;
            for (int i = 0; i < count; i += 2) {
                if (i + 1 < count) {
                    pending[kept++] = mergeTwo(pending[i], pending[i + 1]);
                } else {
                    pending[kept++] = pending[i];
                }
            }
            count = kept;
        }
        return pending[0];
    }

    private ListNode mergeTwo(ListNode a, ListNode b) {
        ListNode dummy = new ListNode(0);
        ListNode tail = dummy;
        while (a != null && b != null) {
            if (a.val <= b.val) {
                tail.next = a;
                a = a.next;
            } else {
                tail.next = b;
                b = b.next;
            }
            tail = tail.next;
        }
        tail.next = (a != null) ? a : b;
        return dummy.next;
    }
}
