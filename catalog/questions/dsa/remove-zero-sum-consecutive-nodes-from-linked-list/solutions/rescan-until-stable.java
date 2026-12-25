class Solution {
    public ListNode removeZeroSumSublists(ListNode head) {
        ListNode dummy = new ListNode(0, head);
        boolean changed = true;
        while (changed) {
            changed = false;
            ListNode node = dummy;
            while (node != null && !changed) {
                long total = 0;
                ListNode probe = node.next;
                while (probe != null) {
                    total += probe.val;
                    if (total == 0) {
                        node.next = probe.next;
                        changed = true;
                        break;
                    }
                    probe = probe.next;
                }
                node = node.next;
            }
        }
        return dummy.next;
    }
}
