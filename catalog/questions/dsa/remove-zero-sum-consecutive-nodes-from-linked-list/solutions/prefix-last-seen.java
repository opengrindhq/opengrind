class Solution {
    public ListNode removeZeroSumSublists(ListNode head) {
        ListNode dummy = new ListNode(0, head);
        Map<Long, ListNode> last = new HashMap<>();
        long total = 0;
        for (ListNode node = dummy; node != null; node = node.next) {
            total += node.val;
            last.put(total, node);
        }
        total = 0;
        for (ListNode node = dummy; node != null; node = node.next) {
            total += node.val;
            // Everything between this node and the last node with the same running sum adds up to zero.
            node.next = last.get(total).next;
        }
        return dummy.next;
    }
}
