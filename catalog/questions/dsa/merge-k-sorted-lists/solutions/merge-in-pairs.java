class Solution {
    public ListNode mergeKLists(ListNode[] lists) {
        if (lists.length == 0) return null;
        ListNode[] pending = lists.clone();
        int count = pending.length;
        while (count > 1) {
            int kept = 0;
            for (int i = 0; i < count; i += 2) {
                ListNode left = pending[i];
                if (i + 1 < count) {
                    ListNode right = pending[i + 1];
                    pending[kept++] = mergeTwo(left, right);
                } else {
                    pending[kept++] = left; // no partner this round: carry it over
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
        tail.next = (a != null) ? a : b; // one list is used up: the other is already in order
        return dummy.next;
    }
}
